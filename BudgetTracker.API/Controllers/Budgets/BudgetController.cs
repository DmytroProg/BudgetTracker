using BudgetTracker.Application.Budgets.CreateBudget;
using BudgetTracker.Application.Budgets.EditBudget;
using BudgetTracker.Application.Budgets.GetBudgetById;
using BudgetTracker.Application.Budgets.GetBudgetsByOwnerId;
using BudgetTracker.Application.Budgets.RemoveBudget;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.API.Controllers.Budgets;

[ApiController]
[Route("api/budgets")]
public class BudgetController : ControllerBase
{
    private readonly ISender _sender;

    public BudgetController(ISender sender)
    {
        _sender = sender;
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBudgetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetBudgetByIdQuery(id);

        var result = await _sender.Send(query, cancellationToken);

        return Ok(result.Value);
    }
    
    [HttpGet("owner/{ownerId}")]
    public async Task<IActionResult> GetBudgetsByOwnerId(
        [FromRoute] Guid ownerId,
        CancellationToken cancellationToken)
    {
        var query = new GetBudgetsByOwnerIdQuery(ownerId);

        var result = await _sender.Send(query, cancellationToken);

        return Ok(result.Value);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateBudget(
        [FromBody] CreateBudgetRequest request,
        CancellationToken cancellationToken)
    {
        var query = new CreateBudgetCommand(
            request.BudgetOwnerId,
            request.BudgetName,
            request.StartAmount,
            request.Currency,
            request.Type);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetBudgetById), new { Id = result.Value }, result.Value);
    }
    
    [HttpPut]
    public async Task<IActionResult> EditBudget(
        [FromBody] EditBudgetRequest request,
        CancellationToken cancellationToken)
    {
        var query = new EditBudgetCommand(
            request.BudgetId,
            request.BudgetName,
            request.Amount,
            request.Type);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }
        
        return Ok();
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> RemoveBudget(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new RemoveBudgetCommand(id);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }
        
        return Ok();
    }
}