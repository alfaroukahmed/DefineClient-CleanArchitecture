using DefineClientClean.Application.DTOs;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.DTOs;
using DefineClientClean.Entities;
using DefineClientClean.Entities;
using DefineClientClean.Enums;
using DefineClientClean.Enums;
using DefineClientClean.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DefineClientClean.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order> AddAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
       
        return order;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .FirstOrDefaultAsync(o => o.OrderId == id);
    }

    public Task UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        return Task.CompletedTask;
    }
    public async Task<IEnumerable<OrderDto>> GetClientOrdersAsync(
    int clientId)
    {
        return await _context.Orders 
            .Where(o => o.ClientId == clientId)
            .Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                ClientId = o.ClientId,
                Amount = o.Amount,
                Status = o.Status.ToString(),
                OrderDate = o.OrderDate,
                FilledQuantity = o.FilledQuantity
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<OrderDto>> GetFilteredOrdersAsync(
     int? clientId,
     DateTime? fromDate,
     DateTime? toDate,
     List<OrderStatus>? status,
     decimal? amount,
     string? sortBy,
     int? cursor)
    {
        var query = _context.Orders
            .Include(o => o.Client)
            .AsQueryable();

        if (clientId.HasValue)
            query = query.Where(o => o.ClientId == clientId.Value);

        if (fromDate.HasValue)
            query = query.Where(o => o.OrderDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(o => o.OrderDate <= toDate.Value);

        if (status != null && status.Any())
        {
            query = query.Where(o => status.Contains(o.Status));
        }

        if (amount.HasValue)
            query = query.Where(o => o.Amount == amount.Value);

        if (cursor.HasValue)
        {
            query = query.Where(o => o.OrderId > cursor.Value);
        }

        query = query
            .OrderBy(o => o.OrderId)
            .Take(20);

        var orders = await query.ToListAsync();

        return orders.Select(o => new OrderDto
        {
            OrderId = o.OrderId,
            ClientId = o.ClientId,
            Amount = o.Amount,
            Status = o.Status.ToString(),
            OrderDate = o.OrderDate
        });
    }
    public async Task<IEnumerable<OrderDto>> GetAdminOrdersAsync(
    int? clientId,
    DateTime? fromDate,
    DateTime? toDate,
    List<OrderStatus>? status,
    decimal? amount,
    string? sortBy,
    int pageNumber,
    int pageSize)
    {
        var query = _context.Orders
            .Include(o => o.Client)
            .AsQueryable();

        if (clientId.HasValue)
        {
            query = query.Where(o =>
                o.ClientId == clientId.Value);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(o =>
                o.OrderDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(o =>
                o.OrderDate <= toDate.Value);
        }

        if (status != null && status.Any())
        {
            query = query.Where(o =>
                status.Contains(o.Status));
        }

        if (amount.HasValue)
        {
            query = query.Where(o =>
                o.Amount == amount.Value);
        }

        if (sortBy?.ToLower() == "date")
        {
            query = query.OrderByDescending(o => o.OrderDate);
        }
        else
        {
            query = query.OrderByDescending(o => o.OrderDate);
        }

        var orders = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return orders.Select(o => new OrderDto
        {
            OrderId = o.OrderId,
            ClientId = o.ClientId,
            Amount = o.Amount,
            Status = o.Status.ToString(),
            OrderDate = o.OrderDate
        });
    }
    public async Task DeleteAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order != null)
        {
            _context.Orders.Remove(order);
        }
    }
}