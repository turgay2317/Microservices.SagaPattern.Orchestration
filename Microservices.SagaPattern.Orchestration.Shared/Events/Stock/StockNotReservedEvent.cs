using MassTransit;

namespace Microservices.SagaPattern.Orchestration.Shared.Events.Stock
{
    /// <summary>
    /// Belli ürünlerin bir sebepten dolayı rezerve edilemediğini bildirir.
    /// </summary> 
    public class StockNotReservedEvent : CorrelatedBy<Guid>
    {
        public Guid CorrelationId { get; }
        public string Reason { get; set; } = string.Empty;

        public StockNotReservedEvent(Guid correlationId)
        {
            CorrelationId = correlationId;
        }
    }
}
