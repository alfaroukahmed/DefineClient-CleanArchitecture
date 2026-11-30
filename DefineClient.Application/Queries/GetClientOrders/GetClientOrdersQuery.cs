using DefineClientClean.Application.DTOs;
using DefineClientClean.DTOs;
using DefineClientClean.Enums;
using MediatR;

namespace DefineClientClean.Application.Queries.Orders.GetClientOrders;


public record AddAsyncQuery(
    int ClientId,
    decimal Amount,
    string OrderType,
    decimal? LimitPrice
) : IRequest<int>;

public record updateAsyncQuery(
    int OrderId,
    int ClientId,
    decimal Amount,
    string OrderType,
    decimal? LimitPrice
) : IRequest<bool>;

public record deleteAsyncQuery(
    int OrderId
) : IRequest<bool>;

public record GetFilteredOrdersAsync(
    int? ClientId,
    DateTime? FromDate,
    DateTime? ToDate,
    List<OrderStatus>? Status,
    decimal? Amount,
    string? SortBy = "Newest",
    int?  Cursor = null
) : IRequest<IEnumerable<OrderDto>>;