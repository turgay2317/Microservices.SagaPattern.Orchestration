using Microservices.SagaPattern.Orchestration.Shared.Messages.Order;

namespace Microservices.SagaPattern.Orchestration.Shared.Events.Order
{
    public class OrderStartedEvent
    {
        public Guid CorrelationId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public decimal Total { get; set; }
        public List<OrderItemMessage> Items { get; set; } = new();
    }
}
