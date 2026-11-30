using MediatR;

namespace DefineClientClean.Application.Commands.Orders.UpdateOrder;

public record UpdateOrderCommand(
    int OrderId,
    decimal Amount,
    int ClientId,
    string Role
) : IRequest<bool>;