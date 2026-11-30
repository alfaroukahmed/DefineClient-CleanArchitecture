using DefineClientClean.Application.Commands.Clients.CreateClient;
using DefineClientClean.Application.Queries.Orders.GetAdminOrders;
using DefineClientClean.Clients_Login_and_responseDTOS;
using DefineClientClean.OrdersDTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefineClient.WebApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("clients")]
    public async Task<IActionResult> CreateClient(
    CreateDTO dto,
    CancellationToken cancellationToken)
    {
        var command = new CreateClientCommand(
            dto.Name,
            dto.NationalId,
            dto.Email,
            dto.Balance,
            dto.Password
        );

        var result = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(result);
    }


    [HttpGet("orders/filter")]
    public async Task<IActionResult> GetAdminOrders(
        [FromQuery] OrderFilterDto filter,
        CancellationToken cancellationToken)
    {
        var query = new GetAdminOrdersQuery(
           filter.ClientId,
            filter.FromDate,
            filter.ToDate,
            filter.Status,
            filter.Amount,
            filter.SortBy,
            filter.PageNumber,
            filter.PageSize
        );

        var orders = await _mediator.Send(
            query,
            cancellationToken);

        return Ok(orders);
    }
}