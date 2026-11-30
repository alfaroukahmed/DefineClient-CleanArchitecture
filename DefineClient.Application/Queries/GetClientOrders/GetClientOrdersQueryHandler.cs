using DefineClientClean.Application.DTOs;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.DTOs;
using DefineClientClean.Enums;
using MediatR;

namespace DefineClientClean.Application.Queries.Orders.GetClientOrders;

public class GetFilteredOrdersAsyncHandler
    : IRequestHandler<GetFilteredOrdersAsync, IEnumerable<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetFilteredOrdersAsyncHandler(
        IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<IEnumerable<OrderDto>> Handle(
    GetFilteredOrdersAsync request,
    CancellationToken cancellationToken)
    {
        Console.WriteLine($"CLIENT ID = {request.ClientId}");


        return await _orderRepository.GetFilteredOrdersAsync(
            clientId: request.ClientId,
            fromDate: request.FromDate,
            toDate: request.ToDate,
            status: request.Status,
            amount: request.Amount,
            sortBy: request.SortBy,
            cursor: request.Cursor);
    }


    //public async Task<IEnumerable<OrderDto>> Handle(
    //    GetFilteredOrdersAsync request,
    //    CancellationToken cancellationToken)
    //{
    //    return await _orderRepository
    //        .GetFilteredOrdersAsync(
    //            request.ClientId,
    //            request.StartDate,
    //            request.EndDate,
    //            string.IsNullOrEmpty(request.Status) ? null : new List<Enums.OrderStatus> { Enum.Parse<Enums.OrderStatus>(request.Status) },
    //            null);
    //}

    //public async Task<IEnumerable<OrderDto>> Handle(
    //       AddAsync request,
    //    CancellationToken cancellationToken)
    //{
    //    return await _orderRepository
    //        .AddAsync(request.ClientId, request.StartDate, request.EndDate, request.Status);
    //}

}