using MassTransit;
using Microservices.SagaPattern.Orchestration.PaymentAPI.Consumers;
using Microservices.SagaPattern.Orchestration.Shared.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<PaymentStartedEventConsumer>();
    configurator.UsingRabbitMq((context, _configure) =>
    {
        _configure.Host(builder.Configuration["RabbitMQ"]);
        _configure.ReceiveEndpoint(QueuePaths.PAYMENT_STARTED_EVENT, e => e.ConfigureConsumer<PaymentStartedEventConsumer>(context));
    });
});

var app = builder.Build();
app.Run();
