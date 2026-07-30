using FluentValidation;
using FluentValidation.AspNetCore;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Client;
using OrderService.Client.Interface;
using OrderService.Data;
using OrderService.Interfaces.Repositories;
using OrderService.Interfaces.Services;
using OrderService.Repositories;
using OrderService.Validators;
using Shared.Common.Extensions;
using Shared.Common.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddDbContext<OrderDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IOrderService, OrderService.Services.OrderService>();

builder.Services.AddHttpClient<IUserServiceClient, UserServiceClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:UserService"]!);
});

builder.Services.AddHttpClient<IProductServiceClient, ProductServiceClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:ProductService"]!);
});

builder.Services.AddHttpClient<IInventoryServiceClient, InventoryServiceClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:InventoryService"]!);
});

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, config) =>
    {
        config.Host("rabbitmq://localhost", c =>
        {
            c.Username("guest");
            c.Password("guest");
        });
    });
});  // Publisher configuration for MassTransit. It tells MassTransit how to connect to RabbitMQ.

builder.Services.AddValidatorsFromAssemblyContaining<PlaceOrderValidator>();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddCurrentUser(); // Gives currentUserId, Role from Api-Gateway 

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseGlobalExceptionMiddleware();

//app.UseSwagger();

//app.UseSwaggerUI();

app.MapControllers();

app.Run();
