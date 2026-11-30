using DefineClientClean.Application.Events;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Entities;
using DefineClientClean.Repositories;
using MediatR;

namespace DefineClientClean.Application.EventHandlers;

public class InvoiceGenerationHandler
    : INotificationHandler<OrderFullyFilledEvent>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IinvoiceRepository _invoiceRepository;

    public InvoiceGenerationHandler(
        IOrderRepository orderRepository,
        IinvoiceRepository invoiceRepository)
    {
        _orderRepository = orderRepository;
        _invoiceRepository = invoiceRepository;
    }

    public async Task Handle(
        OrderFullyFilledEvent notification,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(
            notification.OrderId);

        if (order == null)
            return;
        var tradeValue =
            Math.Round(
                order.Amount * order.FilledQuantity,
                2);

        var commission =
            Math.Round(
                tradeValue * 0.005m,
                2);

        var tax =
            Math.Round(
                commission * 0.15m,
                2);

        var total =
            Math.Round(
                tradeValue + commission + tax,
                2);
        var invoice = new invoice
        {
            OrderId = order.OrderId,
            TradeValue = tradeValue,
            Commission = commission,
            Tax = tax,
            Total = total,
            CreatedAt = DateTime.UtcNow
        };

        await _invoiceRepository.AddAsync(invoice);
    }
}