using BudgetTracker.Application.Abstractions.Messaging;
using BudgetTracker.Application.Exceptions;
using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Budgets;
using BudgetTracker.Domain.Shared;
using BudgetTracker.Domain.Users;

namespace BudgetTracker.Application.Budgets.CreateBudget;

internal sealed class CreateBudgetCommandHandler : ICommandHandler<CreateBudgetCommand, Guid>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBudgetCommandHandler(IBudgetRepository budgetRepository, 
                                      IUserRepository userRepository,
                                      IUnitOfWork unitOfWork)
    {
        _budgetRepository = budgetRepository;
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
    }

    public async Task<Result<Guid>> Handle(CreateBudgetCommand request, CancellationToken cancellationToken)
    {
        var budgetOwner = await _userRepository.GetByIdAsync(request.BudgetOwnerId, cancellationToken);

        if (budgetOwner is null)
        {
            return Result.Failure<Guid>(UserErrors.NotFound);
        }

        var budgets = await _budgetRepository.GetAllByOwnerIdAsync(budgetOwner.Id, cancellationToken);

        if (budgets.Any(b => b.Name.Value.Equals(request.Name)))
        {
            return Result.Failure<Guid>(BudgetErrors.NameAlreadyTaken);
        }

        if (budgets.Length >= Budget.MaxBudgetsCountPerOwner)
        {
            return Result.Failure<Guid>(BudgetErrors.BudgetsPerOwnerOverflow);
        }

        try
        {
            var budgetName = new BudgetName(request.Name);
            var amount = new Money(request.StartAmount, Currency.FromCode(request.CurrencyCode));
            
            var budget = Budget.Create(budgetOwner.Id,
                budgetName,
                amount,
                request.Type);

            _budgetRepository.Add(budget);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return budget.Id;
        }
        catch (ConcurrencyException)
        {
            return Result.Failure<Guid>(BudgetErrors.CannotCreateBudget);
        }
    }
}