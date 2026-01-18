using MassTransit;
using Microservices.SagaPattern.Orchestration.OrderAPI.Consumers;
using Microservices.SagaPattern.Orchestration.OrderAPI.Domain.Entities;
using Microservices.SagaPattern.Orchestration.OrderAPI.Dtos;
using Microservices.SagaPattern.Orchestration.OrderAPI.Persistence;
using Microservices.SagaPattern.Orchestration.Shared.Events.Order;
using Microservices.SagaPattern.Orchestration.Shared.Messages.Order;
using Microservices.SagaPattern.Orchestration.Shared.Settings;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<OrderCompletedEventConsumer>();
    configurator.AddConsumer<OrderFailedEventConsumer>();
    configurator.UsingRabbitMq((context, _configure) =>
    {
        _configure.Host(builder.Configuration["RabbitMQ"]);
        _configure.ReceiveEndpoint(QueuePaths.ORDER_COMPLETED_EVENT, e => e.ConfigureConsumer<OrderCompletedEventConsumer>(context));
        _configure.ReceiveEndpoint(QueuePaths.ORDER_FAILED_EVENT, e => e.ConfigureConsumer<OrderFailedEventConsumer>(context));
    });
});

builder.Services.AddDbContext<OrderDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/create-order", async (CreateOrderDto request, OrderDbContext dbContext, ISendEndpointProvider provider) =>
{
    Order order = new Order();
    order.CustomerId = request.CustomerId;
    order.Items = request.Items.Select(x => new OrderItem { ProductId = x.ProductId, Price = x.Price, Amount = x.Amount }).ToList();
    await dbContext.Orders.AddAsync(order);
    await dbContext.SaveChangesAsync();

    OrderStartedEvent @event = new()
    {
        CorrelationId = Guid.NewGuid(),
        OrderId = order.Id,
        CustomerId = order.CustomerId,
        Total = order.Total,
        Items = order.Items.Select(x => new OrderItemMessage
        {
            Amount = x.Amount,
            Price = x.Price,
            ProductId = x.ProductId
        }).ToList()
    };

    Uri uri = new Uri($"queue:{QueuePaths.STATE_MACHINE}");
    var endpoint = await provider.GetSendEndpoint(uri);
    await endpoint.Send(@event);
});

app.Run();
