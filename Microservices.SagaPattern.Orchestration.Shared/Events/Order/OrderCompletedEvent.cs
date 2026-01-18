namespace Microservices.SagaPattern.Orchestration.Shared.Events.Order
{
    /// <summary>
    /// Sipariş vermenin başarılı olduğunu bildirir.
    /// </summary> 
    public class OrderCompletedEvent
    {
        public int OrderId { get; set; }
    }
}
