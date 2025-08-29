using BudgetTracker.Application.Abstractions.Clock;

namespace BudgetTracker.Infrastructure.Clock;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}