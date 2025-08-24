using BudgetTracker.Domain.Abstractions;
using MediatR;

namespace BudgetTracker.Application.Abstractions.Messaging;

public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{
}