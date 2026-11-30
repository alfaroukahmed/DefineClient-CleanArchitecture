using MediatR;

namespace DefineClientClean.Application.Commands.Orders.CancelOrder;

public record CancelOrderCommand(
    int OrderId
) : IRequest<bool>;