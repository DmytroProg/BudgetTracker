using BudgetTracker.Application.Abstractions.Messaging;
using BudgetTracker.Application.Exceptions;
using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Budgets;
using BudgetTracker.Domain.Shared;

namespace BudgetTracker.Application.Budgets.EditBudget;

internal sealed class EditBudgetCommandHandler : ICommandHandler<EditBudgetCommand>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EditBudgetCommandHandler(IBudgetRepository budgetRepository, IUnitOfWork unitOfWork)
    {
        _budgetRepository = budgetRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(EditBudgetCommand request, CancellationToken cancellationToken)
    {
        var budget = await _budgetRepository.GetByIdAsync(request.BudgetId, cancellationToken);

        if (budget is null)
        {
            return Result.Failure(BudgetErrors.BudgetNotFound);
        }
        
        if (request.Type == BudgetType.Private && budget.BudgetMembers.Count > 1)
        { 
            return Result.Failure(BudgetErrors.TypeCannotBePrivate);
        }

        var budgetName = new BudgetName(request.Name);
        
        if (!await _budgetRepository.IsBudgetNameUniqueForOwner(budget.BudgetOwnerId, budget.Id, budgetName, cancellationToken))
        {
            return Result.Failure<Guid>(BudgetErrors.NameAlreadyTaken);
        }

        var amount = new Money(request.Amount, budget.Currency);

        try
        {
            budget.Update(budgetName, amount, request.Type);
            _budgetRepository.Update(budget);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(BudgetErrors.CannotEditBudget);
        }
    }
}