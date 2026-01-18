using MassTransit;
using Microservices.SagaPattern.Orchestration.Shared.Messages.Order;

namespace Microservices.SagaPattern.Orchestration.Shared.Events.Payment
{
    /// <summary>
    /// Ödemenin bir sebepten ötürü tamamlanamadığını bildirir.
    /// </summary> 
    public class PaymentFailedEvent : CorrelatedBy<Guid>
    {
        public Guid CorrelationId { get; }
        public string Reason { get; set; } = string.Empty;
        public List<OrderItemMessage> Items { get; set; } = new();

        public PaymentFailedEvent(Guid correlationId)
        {
            CorrelationId = correlationId;
        }
    }
}
