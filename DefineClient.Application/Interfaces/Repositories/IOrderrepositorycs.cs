
using DefineClientClean.DTOs;
using DefineClientClean.Entities;
using DefineClientClean.Enums;

namespace DefineClientClean.Application.Interfaces.Repositories;

public interface IOrderRepository
{
    //Task<IEnumerable<Order>> GetByClientIdAsync(int clientId);

    Task<Order?> GetByIdAsync(int id);

    Task<Order> AddAsync(Order order);

    Task UpdateAsync(Order order);

    Task DeleteAsync(int id);

    Task<IEnumerable<OrderDto>> GetClientOrdersAsync(
       int clientId);
    Task<IEnumerable<OrderDto>> GetFilteredOrdersAsync(
        int? clientId,
        DateTime? fromDate,
        DateTime? toDate,
        List<OrderStatus>? status,
        decimal? amount,
        string? sortBy,
         int? cursor);

    Task<IEnumerable<OrderDto>> GetAdminOrdersAsync(
        int? clientId,
        DateTime? fromDate,
        DateTime? toDate,
        List<OrderStatus>? status,
        decimal? amount,
        string? sortBy,
        int pageNumber,
        int pageSize);
}