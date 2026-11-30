using DefineClientClean.Application.Commands.Orders.CancelOrder;
using DefineClientClean.Application.Commands.Orders.PlaceOrder;
using DefineClientClean.Application.Commands.Orders.UpdateOrder;
using DefineClientClean.Application.Queries.Orders.GetAdminOrders;
using DefineClientClean.Application.Queries.Orders.GetClientOrders;
using DefineClientClean.OrdersDTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DefineClientClean.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> PlaceOrder(
        PlaceOrderCommand command,
        CancellationToken cancellationToken)
    {
        var orderId = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(orderId);
    }
    

   
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
    int id,
    Update dto,
    CancellationToken cancellationToken)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        var clientIdClaim = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (clientIdClaim == null)
            return Unauthorized();

        var clientId = int.Parse(clientIdClaim);

        var command = new UpdateOrderCommand(
            id,
            dto.Amount,
            clientId,
            role ?? string.Empty);

        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id}/cancel")]
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> CancelOrder(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CancelOrderCommand(id),
            cancellationToken);

        if (!result)
            return NotFound();

        return NoContent();
    }
}