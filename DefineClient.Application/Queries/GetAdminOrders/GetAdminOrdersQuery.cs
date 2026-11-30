using DefineClientClean.DTOs;
using DefineClientClean.Enums;
using MediatR;

namespace DefineClientClean.Application.Queries.Orders.GetAdminOrders;

public record GetAdminOrdersQuery(
    int? ClientId,
    DateTime? FromDate,
    DateTime? ToDate,
    List<OrderStatus>? Status,
    decimal? Amount,
    string? SortBy = "Newest",
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<IEnumerable<OrderDto>>;