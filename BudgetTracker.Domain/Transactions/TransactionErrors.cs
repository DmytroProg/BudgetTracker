using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Transactions;

public static class TransactionErrors
{
    public static Error IncorrectCategory => new(
        "Transaction.IncorrectCategory",
        "Current budget does not have such category");
    
    public static Error IncorrectMember => new(
        "Transaction.IncorrectMember",
        "Current budget does not contain this member");
    
    public static Error IncorrectCurrency => new(
        "Transaction.IncorrectCurrency",
        "Current budget does not allow transaction of such currency");
}