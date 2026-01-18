using MassTransit;

namespace Microservices.SagaPattern.Orchestration.Shared.Events.Payment
{
    /// <summary>
    /// Ödemenin tamamlandığını bildirir.
    /// </summary> 
    public class PaymentCompletedEvent : CorrelatedBy<Guid>
    {
        public Guid CorrelationId { get; }

        public PaymentCompletedEvent(Guid correlationId)
        {
            CorrelationId = correlationId;
        }
    }
}
