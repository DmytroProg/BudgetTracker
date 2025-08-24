using BudgetTracker.Domain.Abstractions;
using MediatR;

namespace BudgetTracker.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>> { }