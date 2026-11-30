using MediatR;
using DefineClientClean.Application.Interfaces.Repositories;

namespace DefineClientClean.Application.Commands.Orders.UpdateOrder;

public class UpdateOrderCommandHandler
    : IRequestHandler<UpdateOrderCommand, bool>
{
    private readonly IOrderRepository _orderRepository;

    public UpdateOrderCommandHandler(
        IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<bool> Handle(
        UpdateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await _orderRepository
            .GetByIdAsync(request.OrderId);

        if (existing == null)
            return false;

        if (request.Role != "Admin" &&
            existing.ClientId != request.ClientId)
        {
            throw new UnauthorizedAccessException(
                "You are not allowed to update this order.");
        }

        existing.Amount = request.Amount;

        await _orderRepository.UpdateAsync(existing);

        return true;
    }
}