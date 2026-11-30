using DefineClientClean.Application.Commands.Orders.CancelOrder;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Enums;
using MediatR;

namespace DefineClientClean.Application.Commands.Orders.CancelOrder;

public class CancelOrderCommandHandler
    : IRequestHandler<CancelOrderCommand, bool>
{
    private readonly IOrderRepository _orderRepository;

    public CancelOrderCommandHandler(
        IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<bool> Handle(
        CancelOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepository
           .GetByIdAsync(request.OrderId);

        if (order == null)
            return false;

        order.Status = OrderStatus.Cancelled;

        await _orderRepository.UpdateAsync(order);

        return true;
    }
}