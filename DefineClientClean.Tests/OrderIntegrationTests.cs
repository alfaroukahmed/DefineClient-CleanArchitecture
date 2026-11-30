using System.Net;
using System.Net.Http.Json;
using DefineClientClean.Application.Commands.Orders.ExecuteOrder;
using DefineClientClean.Enums;
using DefineClientClean.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DefineClientClean.IntegrationTests;

public class OrderIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public OrderIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Order_Should_Create_Execution_And_Invoice_With_Correct_Totals()
    {
        // Arrange
        var request = new
        {
            clientid = 2002,
            Amount = 1250.75m,
            OrderType = OrderType.Market,
            LimitPrice = 1250.75m
        };

        // Act - Create Order
        var response = await _client.PostAsJsonAsync(
            "/api/Orders",
            request);

        var responseBody = await response.Content.ReadAsStringAsync();

        Console.WriteLine($"Status: {response.StatusCode}");
        Console.WriteLine($"Body: {responseBody}");

        // Assert - Order Created
            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);

        var orderId =
            await response.Content.ReadFromJsonAsync<int>();

        Assert.True(orderId > 0);

        // Act - Execute Order
        using (var scope = _factory.Services.CreateScope())
        {
            var mediator = scope.ServiceProvider
                .GetRequiredService<IMediator>();

            await mediator.Send(
                new ExecuteOrderCommand(
                    orderId,
                    8,
                    1250.75m));
        }

        // Assert - Order, Execution and Invoice
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            // Order
            var order = await db.Orders
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

            Assert.NotNull(order);

            Assert.Equal(
                OrderStatus.Filled,
                order!.Status);

            Assert.Equal(
                8,
                order.FilledQuantity);

            // Execution
            var execution = await db.Executions
                .FirstOrDefaultAsync(
                    x => x.OrderId == orderId);

            Assert.NotNull(execution);

            Assert.Equal(
                8,
                execution!.Quantity);

            Assert.Equal(
                1250.75m,
                execution.Price);

            // Invoice
            var invoice = await db.Invoices
                .FirstOrDefaultAsync(
                    x => x.OrderId == orderId);

            Assert.NotNull(invoice);

            Assert.Equal(
                orderId,
                invoice!.OrderId);

            // Worked-example totals
            Assert.Equal(
                10006.00m,
                invoice.TradeValue);

            Assert.Equal(
                50.03m,
                invoice.Commission);

            Assert.Equal(
                7.50m,
                invoice.Tax);

            Assert.Equal(
                10063.53m,
                invoice.Total);
        }
    }
}