using BudgetTracker.Application.Abstractions.Messaging;
using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Budgets;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Application.Budgets.GetBudgetById;

internal sealed class GetBudgetByIdQueryHandler : IQueryHandler<GetBudgetByIdQuery, BudgetResponse?>
{
    private readonly IDbSetProvider _dbSetProvider;

    public GetBudgetByIdQueryHandler(IDbSetProvider dbSetProvider)
    {
        _dbSetProvider = dbSetProvider;
    }
    
    public async Task<Result<BudgetResponse?>> Handle(GetBudgetByIdQuery request, CancellationToken cancellationToken)
    {
        return await _dbSetProvider.GetAll<Budget>()
            .Include(b => b.BudgetMembers)
            .ThenInclude(b => b.UserIcon)
            .Select(b => new BudgetResponse
            {
                Id = b.Id,
                Name = b.Name.Value,
                Amount = b.BudgetAmount.Amount,
                Currency = b.BudgetAmount.Currency.Code,
                BudgetType = b.BudgetType,
                BudgetOwnerId = b.BudgetOwnerId,
                Members = b.BudgetMembers.Select(m => new BudgetMemberResponse
                {
                    Id = m.Id,
                    FirstName = m.FirstName.Value,
                    LastName = m.LastName.Value,
                    Email = m.Email.Value,
                    UserIconPath = m.UserIcon.Path,
                    UserIconColor = m.UserIcon.Color
                }),
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}