using MassTransit;

namespace Microservices.SagaPattern.Orchestration.Shared.Events.Payment
{
    public class PaymentStartedEvent : CorrelatedBy<Guid>
    {
        public Guid CorrelationId { get; }
        public decimal Total { get; set; }

        public PaymentStartedEvent(Guid correlationId)
        {
            CorrelationId = correlationId;
        }
    }
}
