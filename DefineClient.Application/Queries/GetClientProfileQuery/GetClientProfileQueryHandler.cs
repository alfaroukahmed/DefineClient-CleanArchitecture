using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.DTOs;
using DefineClientClean.Repositories;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DefineClientClean.Application.Queries.Clients.GetClientProfile;

public class GetClientProfileQueryHandler
    : IRequestHandler<GetClientProfileQuery, ClientProfileWithOrdersDto?>
{
    private readonly IClientRepository _clientRepository;
    private readonly IMemoryCache _cache;
    private readonly IOrderRepository _orderRepository;

    public GetClientProfileQueryHandler(
     IClientRepository clientRepository,
     IOrderRepository orderRepository,
     IMemoryCache cache)
    {
        _clientRepository = clientRepository;
        _orderRepository = orderRepository;
        _cache = cache;
    }

    public async Task<ClientProfileWithOrdersDto?> Handle(
        GetClientProfileQuery request,
        CancellationToken cancellationToken)
    {
        //var cacheKey = $"client-profile-{request.ClientId}";

        //if (_cache.TryGetValue(cacheKey, out ClientProfileWithOrdersDto? cachedClient))
        //{
        //    Console.WriteLine("CACHE HIT");
        //    return cachedClient;
        //}
        Console.WriteLine("=== GetClientProfile Handler Executed ===");
        var cacheKey = $"ClientProfile_{request.ClientId}";

        if (_cache.TryGetValue(cacheKey, out ClientProfileWithOrdersDto? cachedProfile))
        {
            Console.WriteLine("CACHE HIT");
            return cachedProfile!;
        }
        Console.WriteLine("CACHE MISS - DATABASE");
        var client = await _clientRepository.GetByIdAsync(request.ClientId);
        var orders = await _orderRepository.GetClientOrdersAsync(request.ClientId);

        if (client == null)
        {
            return null;
        }
        var clientDto = new ClientProfileWithOrdersDto
        {
            ClientId = client.ClientId,
            Name = client.Name,
            NationalId = client.NationalId,
            Email = client.Email,
            Balance = client.Balance,
            IsActive = client.isactive,
            Role = client.Role,
            RiskId = client.RiskId,
            Orders = orders ?? Enumerable.Empty<OrderDto>()
        };
        _cache.Set(
     cacheKey,
     clientDto,
     new MemoryCacheEntryOptions
     {
         SlidingExpiration = TimeSpan.FromMinutes(5)
     });

        return clientDto;

    }
}