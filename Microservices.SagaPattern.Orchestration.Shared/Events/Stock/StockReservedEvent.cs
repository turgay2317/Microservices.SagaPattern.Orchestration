using MassTransit;
using Microservices.SagaPattern.Orchestration.Shared.Messages.Order;

namespace Microservices.SagaPattern.Orchestration.Shared.Events.Stock
{
    /// <summary>
    /// Belli ürünlerin stoğunun rezerve edildiğini bildirir.
    /// </summary> 
    public class StockReservedEvent : CorrelatedBy<Guid>
    {
        public Guid CorrelationId { get; }
        public List<OrderItemMessage> Items = new();

        public StockReservedEvent(Guid correlationId)
        {
            CorrelationId = correlationId;
        }
    }
}
