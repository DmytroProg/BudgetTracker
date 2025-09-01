using BudgetTracker.Domain.Budgets.Events;
using MediatR;

namespace BudgetTracker.Application.Budgets.CreateBudget;

internal sealed class CreateBudgetDomainEventHandler : INotificationHandler<BudgetCreatedDomainEvent>
{
    public Task Handle(BudgetCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}