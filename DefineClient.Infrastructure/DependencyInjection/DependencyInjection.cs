using DefineClientClean.Application.Interfaces;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Infrastructure.Repositories;
using DefineClientClean.Repositories;
using Microsoft.Extensions.DependencyInjection;
using DefineClientClean.Infrastructure.Persistence;
namespace DefineClientClean.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IExecutionRepository, ExecutionRepository>();
        services.AddScoped<IinvoiceRepository, InvoiceRepository>();
        services.AddScoped<ITransactionManager, TransactionManager>();
        return services;
    }
}