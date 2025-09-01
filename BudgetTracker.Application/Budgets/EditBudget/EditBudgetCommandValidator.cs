using BudgetTracker.Domain.Budgets;
using FluentValidation;

namespace BudgetTracker.Application.Budgets.EditBudget;

public sealed class EditBudgetCommandValidator : AbstractValidator<EditBudgetCommand>
{
    public EditBudgetCommandValidator()
    {
        RuleFor(b => b.BudgetId)
            .NotEmpty()
            .WithMessage("The budget id must not be empty");
        
        RuleFor(b => b.Name)
            .MaximumLength(Budget.MaxNameLength)
            .WithMessage(BudgetErrors.NameExceedMaxLength)
            .NotEmpty()
            .WithMessage("The budget name must not be empty");
        
        RuleFor(b => b.Amount)
            .GreaterThanOrEqualTo(0m)
            .WithMessage(BudgetErrors.NegativeAmount)
            .LessThanOrEqualTo(Budget.MaxBudgetAmount)
            .WithMessage(BudgetErrors.AmountExceedLimit);
    }
}