using MediatR;

namespace DefineClientClean.Application.Commands.Orders.ExecuteOrder;

public record ExecuteOrderCommand(
    int OrderId,
    int Quantity,
    decimal Price
) : IRequest;