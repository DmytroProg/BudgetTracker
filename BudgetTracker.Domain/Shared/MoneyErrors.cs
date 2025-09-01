using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Shared;

public static class MoneyErrors
{
    public static Error NotSupportedCurrency => new(
        "Money.NotSupportedCurrency",
        "This currency is currently not supported");
}