using DefineClientClean.Application.DTOs;
using DefineClientClean.Application.Features.Clients.Commands;
using DefineClientClean.Application.Queries.Clients.GetClientProfile;
using DefineClientClean.Application.Queries.Clients.GetClientProfile;
using DefineClientClean.Application.Queries.Orders.GetClientOrders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DefineClientClean.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Client")]
public class ClientController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("Orders for Client/filter")]
    public async Task<IActionResult> GetMyOrders(
        [FromQuery] ClientOrderFilterDto filter,
        CancellationToken cancellationToken)
    {
        var clientIdClaim = User.FindFirst("ClientId")?.Value;

        if (!int.TryParse(clientIdClaim, out var clientId))
        {
            return Unauthorized("ClientId claim is missing or invalid.");
        }

        var query = new GetFilteredOrdersAsync(
           clientId,
           filter.FromDate,
           filter.ToDate,
           filter.Status,
           filter.Amount,
           filter.SortBy,
           filter.Cursor

       );
        var orders = await _mediator.Send(
            query,
            cancellationToken);

        return Ok(orders);
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetMyProfile(
    CancellationToken cancellationToken)
    {
        var clientIdClaim = User.FindFirst("ClientId")?.Value;

        if (!int.TryParse(clientIdClaim, out var clientId))
        {
            return BadRequest($"ClientId claim = {clientIdClaim}");
        }

        var query = new GetClientProfileQuery(clientId);

        var client = await _mediator.Send(
            query,
            cancellationToken);

        if (client == null)
        {
            return NotFound("Client not found.");
        }

        return Ok(client);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClient(
    int id,
    [FromBody] UpdateClientCommand command,
    CancellationToken cancellationToken)
    {
        if (id != command.ClientId)
            return BadRequest("Client ID mismatch.");

        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
            return NotFound($"Client with ID {id} not found.");

        return NoContent();
    }
}