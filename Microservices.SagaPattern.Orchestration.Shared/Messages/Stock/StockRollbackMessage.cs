using Microservices.SagaPattern.Orchestration.Shared.Messages.Order;

namespace Microservices.SagaPattern.Orchestration.Shared.Messages.Stock
{
    /// <summary>
    /// Ayrılan stokları rollback ederek geri getirir.
    /// </summary> 
    public class StockRollbackMessage
    {
        public List<OrderItemMessage> RollbackedItems { get; set; } = new();
    }
}
