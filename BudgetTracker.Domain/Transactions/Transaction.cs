using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Budgets;
using BudgetTracker.Domain.Shared;
using BudgetTracker.Domain.Transactions.Events;

namespace BudgetTracker.Domain.Transactions;

public sealed class Transaction : Entity
{
    public Transaction(Guid id,
                       Guid budgetId,
                       Guid categryId,
                       Description description,
                       Money amount,
                       DateTime createdOn) : base(id)
    {
        BudgetId = budgetId;
        CategoryId = categryId;
        Description = description;
        Amount = amount;
        CreatedOn = createdOn;
    }
    
    private Transaction(){}
    
    public Guid BudgetId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid CategoryId { get; private set; }
    public Description Description { get; private set; }
    public Money Amount { get; private set; }
    public DateTime CreatedOn { get; private set; }

    public static Result<Transaction> CreateTransaction(Budget budget,
                                                Guid userId,
                                                Guid categoryId,
                                                Description description,
                                                Money amount,
                                                DateTime utcNow)
    {
        if (budget.Categories.All(c => c.Id != categoryId))
        {
            return Result.Failure<Transaction>(TransactionErrors.IncorrectCategory);
        }

        if (budget.BudgetMembers.All(m => m.Id != userId) && budget.BudgetOwnerId != userId)
        {
            return Result.Failure<Transaction>(TransactionErrors.IncorrectMember);
        }

        if (budget.Currency != amount.Currency)
        {
            return Result.Failure<Transaction>(TransactionErrors.IncorrectCurrency);
        }
        
        var transaction = new Transaction(Guid.NewGuid(),
                                          budget.Id,
                                          categoryId,
                                          description,
                                          amount,
                                          utcNow);

        transaction.RaiseDomainEvent(new TransactionAddedDomainEvent(transaction.Id));
        
        return transaction;
    }
}