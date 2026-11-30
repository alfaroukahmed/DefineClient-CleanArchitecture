using DefineClientClean.Enums;
using MediatR;

namespace DefineClientClean.Application.Commands.Orders.PlaceOrder;

public record PlaceOrderCommand(
    int clientid,
    decimal Amount,
    OrderType OrderType,
    decimal? LimitPrice
) : IRequest<int>;