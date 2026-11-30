using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.DTOs;
using MediatR;

namespace DefineClientClean.Application.Queries.Orders.GetAdminOrders;

public class GetAdminOrdersQueryHandler
    : IRequestHandler<GetAdminOrdersQuery, IEnumerable<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetAdminOrdersQueryHandler(
        IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<IEnumerable<OrderDto>> Handle(
        GetAdminOrdersQuery request,
        CancellationToken cancellationToken)
    {
        return await _orderRepository.GetAdminOrdersAsync(
            clientId: request.ClientId,
            fromDate: request.FromDate,
            toDate: request.ToDate,
            status: request.Status,
            amount: request.Amount,
            sortBy: request.SortBy,
            pageNumber: request.PageNumber,
            pageSize: request.PageSize
        );
    }
}