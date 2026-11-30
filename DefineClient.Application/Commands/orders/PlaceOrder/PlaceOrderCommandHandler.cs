using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Entities;
using DefineClientClean.Enums;
using MediatR;

namespace DefineClientClean.Application.Commands.Orders.PlaceOrder;

public class PlaceOrderCommandHandler
    : IRequestHandler<PlaceOrderCommand, int>
{
    private readonly IOrderRepository _orderRepository;

    public PlaceOrderCommandHandler(
        IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<int> Handle(
        PlaceOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = new Order
        {
            ClientId=request.clientid,
            Amount = request.Amount,
            OrderType = request.OrderType,
            LimitPrice = request.LimitPrice,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            FilledQuantity = 0
        };

        var result = await _orderRepository.AddAsync(order);

        return result.OrderId;
    }
}