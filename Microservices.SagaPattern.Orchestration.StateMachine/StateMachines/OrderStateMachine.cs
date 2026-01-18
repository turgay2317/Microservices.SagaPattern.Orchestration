using MassTransit;
using Microservices.SagaPattern.Orchestration.Shared.Events.Order;
using Microservices.SagaPattern.Orchestration.Shared.Events.Payment;
using Microservices.SagaPattern.Orchestration.Shared.Events.Stock;
using Microservices.SagaPattern.Orchestration.Shared.Messages.Stock;
using Microservices.SagaPattern.Orchestration.Shared.Settings;
using Microservices.SagaPattern.Orchestration.StateMachine.StateInstance;

namespace Microservices.SagaPattern.Orchestration.StateMachine.StateMachines
{
    public class OrderStateMachine : MassTransitStateMachine<OrderStateInstance>
    {
        // Events
        public Event<OrderStartedEvent> OrderStartedEvent { get; set; }
        public Event<StockReservedEvent> StockReservedEvent { get; set; }
        public Event<StockNotReservedEvent> StockNotReservedEvent { get; set; }
        public Event<PaymentCompletedEvent> PaymentCompletedEvent { get; set; }
        public Event<PaymentFailedEvent> PaymentFailedEvent { get; set; }

        // States
        public State OrderCreated { get; set; }
        public State StockReserved { get; set; }
        public State StockNotReserved { get; set; }
        public State PaymentCompleted { get; set; }
        public State PaymentFailed { get; set; }

        public OrderStateMachine()
        {
            InstanceState(instance => instance.CurrentState);

            // Event Management
            Event(() => OrderStartedEvent, x =>
            {
                x.CorrelateById(ctx => ctx.Message.CorrelationId); // Gelen mesajın CorrelationId'sine göre saga instance'ını bul
                x.SelectId(ctx => ctx.Message.CorrelationId); // Eğer yoksa yeni bir saga başlatmak için yeni CorrelationId üret
            });

            Event(() => StockReservedEvent, x =>
            {
                x.CorrelateById(ctx => ctx.Message.CorrelationId);
            });

            Event(() => StockNotReservedEvent, x =>
            {
                x.CorrelateById(ctx => ctx.Message.CorrelationId);
            });

            Event(() => PaymentCompletedEvent, x =>
            {
                x.CorrelateById(ctx => ctx.Message.CorrelationId);
            });

            Event(() => PaymentFailedEvent, x =>
            {
                x.CorrelateById(ctx => ctx.Message.CorrelationId);
            });

            // State Management

            // OrderStartedEvent geldiğinde Instance'a ilgili dataları set et ve CurrentState=OrderCreatedState yap ilerle.
            // Context Instance: Veritabanındaki siparişi temsil eder.
            // Context Data: O anki eventten gelen ilgili datayı temsil eder.
            Initially(When(OrderStartedEvent)
                .Then(context =>
                {
                    context.Instance.OrderId = context.Data.OrderId;
                    context.Instance.CustomerId = context.Data.CustomerId;
                })
                .TransitionTo(OrderCreated)
                .Send(new Uri($"queue:{QueuePaths.ORDER_CREATED_EVENT}"), context =>
                    new OrderCreatedEvent(context.Instance.CorrelationId)
                    {
                        Items = context.Data.Items
                    }
                ));

            During(OrderCreated,
                When(StockReservedEvent)
                .TransitionTo(StockReserved)
                .Send(new Uri($"queue:{QueuePaths.PAYMENT_STARTED_EVENT}"), context =>
                    new PaymentStartedEvent(context.Instance.CorrelationId)
                    {
                        Total = context.Data.Items.Sum(x => x.Amount * x.Price)
                    }),
                When(StockNotReservedEvent)
                .TransitionTo(StockNotReserved)
                .Send(new Uri($"queue:{QueuePaths.ORDER_FAILED_EVENT}"), context =>
                    new OrderFailedEvent
                    {
                        OrderId = context.Instance.OrderId,
                        Reason = context.Data.Reason,
                    })
                );

            During(StockReserved,
                When(PaymentCompletedEvent)
                .TransitionTo(PaymentCompleted)
                .Send(new Uri($"queue:{QueuePaths.ORDER_COMPLETED_EVENT}"), context =>
                new OrderCompletedEvent
                {
                    OrderId = context.Instance.OrderId
                })
                .Finalize(),
                When(PaymentFailedEvent)
                .TransitionTo(PaymentFailed)
                .Send(new Uri($"queue:{QueuePaths.ORDER_FAILED_EVENT}"), context =>
                 new OrderFailedEvent
                 {
                     OrderId = context.Instance.OrderId,
                     Reason = context.Data.Reason
                 })
                .Send(new Uri($"queue:{QueuePaths.STOCK_ROLLBACK_MESSAGE}"), context =>
                 new StockRollbackMessage
                 {
                     RollbackedItems = context.Data.Items
                 })
                );

            SetCompletedWhenFinalized();
        }
    }
}
