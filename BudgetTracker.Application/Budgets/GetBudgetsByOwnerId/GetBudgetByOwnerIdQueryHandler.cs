using BudgetTracker.Application.Abstractions.Messaging;
using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Budgets;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Application.Budgets.GetBudgetsByOwnerId;

internal sealed class GetBudgetByOwnerIdQueryHandler : IQueryHandler<GetBudgetsByOwnerIdQuery, BudgetByOwnerResponse[]>
{
    private readonly IDbSetProvider _dbSetProvider;

    public GetBudgetByOwnerIdQueryHandler(IDbSetProvider dbSetProvider)
    {
        _dbSetProvider = dbSetProvider;
    }

    public async Task<Result<BudgetByOwnerResponse[]>> Handle(GetBudgetsByOwnerIdQuery request, CancellationToken cancellationToken)
    {
        return await _dbSetProvider.GetAll<Budget>()
            .Include(b => b.BudgetMembers)
            .ThenInclude(b => b.UserIcon)
            .Where(b => b.BudgetOwnerId == request.BudgetOwnerId)
            .OrderBy(b => b.Name)
            .Select(b => new BudgetByOwnerResponse
            {
                Id = b.Id,
                Name = b.Name.Value,
                Amount = b.BudgetAmount.Amount,
                Currency = b.BudgetAmount.Currency.Code,
                BudgetType = b.BudgetType,
                Members = b.BudgetMembers.Select(m => new MemberResponse
                {
                    Id = m.Id,
                    UserIconPath = m.UserIcon.Path,
                    UserIconColor = m.UserIcon.Color
                }),
            })
            .ToArrayAsync(cancellationToken);
    }
}