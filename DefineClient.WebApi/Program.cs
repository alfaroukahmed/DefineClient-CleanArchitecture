using DefineClient.Infrastructure.Authentication;
using DefineClientClean.Application.Behaviors;
using DefineClientClean.Application.Commands.Orders.PlaceOrder;
using DefineClientClean.Application.Interfaces;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Infrastructure.DependencyInjection;
using DefineClientClean.Infrastructure.Persistence;
using DefineClientClean.Infrastructure.Repositories;
using MediatR;
using FluentValidation;
using DefineClientClean.Application.Validators;
using DefineClientClean.Application.Behaviors;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;


var builder = WebApplication.CreateBuilder(args);


// JWT Configuration

var jwtSettings = builder.Configuration.GetSection("Jwt");

var jwtKey = jwtSettings["Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ClockSkew = TimeSpan.Zero
        };
    });

//record transaction manager
builder.Services.AddScoped<
    ITransactionManager,
    TransactionManager>();

// Infrastructure

builder.Services.AddInfrastructure();

// Database

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// Repositories

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// JWT Service

builder.Services.AddScoped<IJwtService, JwtService>();

// MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(PlaceOrderCommand).Assembly);

    cfg.AddOpenBehavior(
        typeof(ValidationBehavior<,>));

    cfg.AddOpenBehavior(
        typeof(TransactionBehavior<,>));

    cfg.AddOpenBehavior(
    typeof(LoggingBehavior<,>));

});
// Imemorycache
builder.Services.AddMemoryCache();

builder.Services.AddValidatorsFromAssembly(
    typeof(CreateClientCommandValidator).Assembly);

//builder.Services.AddMediatR(cfg =>
//{
//    cfg.RegisterServicesFromAssembly(
//        typeof(PlaceOrderCommand).Assembly);

//    cfg.AddOpenBehavior(
//        typeof(ValidationBehavior<,>));
//});

// Health Check

builder.Services.AddHealthChecks();


// Controllers

builder.Services.AddControllers();

// OpenAPI / Scalar

builder.Services.AddOpenApi();

// Authorization


builder.Services.AddAuthorization();


// Build

var app = builder.Build();



// HTTP Request Pipeline


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// Health endpoint


app.MapHealthChecks("/health");

app.Run();
public partial class Program
{
}