using BudgetTracker.Application.Abstractions.Messaging;
using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Budgets;

namespace BudgetTracker.Application.Budgets.RemoveBudget;

internal sealed class RemoveBudgetCommandHandler : ICommandHandler<RemoveBudgetCommand>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveBudgetCommandHandler(IBudgetRepository budgetRepository, 
                                      IUnitOfWork unitOfWork)
    {
        _budgetRepository = budgetRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(RemoveBudgetCommand request, CancellationToken cancellationToken)
    {
        var budget = await _budgetRepository.GetByIdAsync(request.BudgetId, cancellationToken);

        if (budget is null)
        {
            return Result.Failure(BudgetErrors.BudgetNotFound);
        }

        _budgetRepository.Remove(budget);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}