using DefineClientClean.Application.Events;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Entities;
using DefineClientClean.Enums;
using DefineClientClean.Repositories;
using MediatR;

namespace DefineClientClean.Application.Commands.Orders.ExecuteOrder;

public class ExecuteOrderCommandHandler
    : IRequestHandler<ExecuteOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IExecutionRepository _executionRepository;
    private readonly IPublisher _publisher;

    public ExecuteOrderCommandHandler(
        IOrderRepository orderRepository,
        IExecutionRepository executionRepository,
        IPublisher publisher)
    {
        _orderRepository = orderRepository;
        _executionRepository = executionRepository;
        _publisher = publisher;
    }

    public async Task Handle(
        ExecuteOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(
            request.OrderId);

        if (order == null)
        {
            throw new KeyNotFoundException(
                $"Order with ID {request.OrderId} was not found.");
        }

        var execution = new Execution
        {
            OrderId = order.OrderId,
            Quantity = request.Quantity,
            Price = request.Price,
            ExecutedAt = DateTime.UtcNow
        };

        await _executionRepository.AddAsync(execution);

        order.FilledQuantity = request.Quantity;
        order.Status = OrderStatus.Filled;

        await _orderRepository.UpdateAsync(order);

        await _publisher.Publish(
            new OrderFullyFilledEvent(order.OrderId),
            cancellationToken);
    }
}