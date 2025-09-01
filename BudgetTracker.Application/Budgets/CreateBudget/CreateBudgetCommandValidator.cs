using BudgetTracker.Domain.Budgets;
using BudgetTracker.Domain.Shared;
using FluentValidation;

namespace BudgetTracker.Application.Budgets.CreateBudget;

public sealed class CreateBudgetCommandValidator : AbstractValidator<CreateBudgetCommand>
{
    public CreateBudgetCommandValidator()
    {
        RuleFor(b => b.Name)
            .MaximumLength(Budget.MaxNameLength)
            .WithMessage(BudgetErrors.NameExceedMaxLength)
            .NotEmpty()
            .WithMessage("The budget name must not be empty");

        RuleFor(b => b.BudgetOwnerId)
            .NotEmpty()
            .WithMessage("The budget must have an owner");

        RuleFor(b => b.StartAmount)
            .GreaterThanOrEqualTo(0m)
            .WithMessage(BudgetErrors.NegativeAmount)
            .LessThanOrEqualTo(Budget.MaxBudgetAmount)
            .WithMessage(BudgetErrors.AmountExceedLimit);

        RuleFor(b => b.CurrencyCode)
            .Must(code => Currency.All.Any(c => c.Code.Equals(code)))
            .WithMessage(MoneyErrors.NotSupportedCurrency);
    }
}