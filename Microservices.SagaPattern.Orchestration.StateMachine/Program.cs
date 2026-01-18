using MassTransit;
using Microservices.SagaPattern.Orchestration.Shared.Settings;
using Microservices.SagaPattern.Orchestration.StateMachine.StateDbContexts;
using Microservices.SagaPattern.Orchestration.StateMachine.StateInstance;
using Microservices.SagaPattern.Orchestration.StateMachine.StateMachines;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddSagaStateMachine<OrderStateMachine, OrderStateInstance>()
    .EntityFrameworkRepository(options =>
    {
        options.AddDbContext<DbContext, OrderStateDbContext>((provider, _builder) =>
        {
            _builder.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
        });
    });

    configurator.UsingRabbitMq((context, _configure) =>
    {
        _configure.Host(builder.Configuration["RabbitMQ"]);
        _configure.ReceiveEndpoint(QueuePaths.STATE_MACHINE, e => e.ConfigureSaga<OrderStateInstance>(context));
    });
});

var host = builder.Build();
host.Run();
