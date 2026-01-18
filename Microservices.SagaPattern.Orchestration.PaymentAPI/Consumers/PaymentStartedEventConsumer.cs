using MassTransit;
using Microservices.SagaPattern.Orchestration.Shared.Events.Payment;
using Microservices.SagaPattern.Orchestration.Shared.Settings;

namespace Microservices.SagaPattern.Orchestration.PaymentAPI.Consumers
{
    public class PaymentStartedEventConsumer(ISendEndpointProvider provider) : IConsumer<PaymentStartedEvent>
    {
        public async Task Consume(ConsumeContext<PaymentStartedEvent> context)
        {
            var endpoint = await provider.GetSendEndpoint(new Uri($"queue:{QueuePaths.STATE_MACHINE}"));
            var @event = context.Message;
            int isSucceed = Random.Shared.Next(0, 2);

            if (isSucceed == 1)
            {
                PaymentCompletedEvent paymentCompletedEvent = new PaymentCompletedEvent(@event.CorrelationId);
                await endpoint.Send(paymentCompletedEvent);
            }
            else
            {
                PaymentFailedEvent paymentFailedEvent = new PaymentFailedEvent(@event.CorrelationId) { Reason = "Credit card limit is exceeded", };
                await endpoint.Send(paymentFailedEvent);
            }
        }
    }
}
