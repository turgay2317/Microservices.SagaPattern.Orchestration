using MassTransit;
using Microservices.SagaPattern.Orchestration.Shared.Messages.Order;

namespace Microservices.SagaPattern.Orchestration.Shared.Events.Order
{
    /// <summary>
    /// Siparişin oluşturulduğunu bildirir.
    /// </summary> 
    public class OrderCreatedEvent : CorrelatedBy<Guid>
    {
        public Guid CorrelationId { get; }
        public List<OrderItemMessage> Items { get; set; } = new();

        public OrderCreatedEvent(Guid correlationId)
        {
            CorrelationId = correlationId;
        }
    }
}
