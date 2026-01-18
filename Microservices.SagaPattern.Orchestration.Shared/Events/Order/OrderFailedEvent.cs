namespace Microservices.SagaPattern.Orchestration.Shared.Events.Order
{
    /// <summary>
    /// Sipariş vermenin bir sebepten ötürü başarısız olduğunu bildirir.
    /// </summary> 
    public class OrderFailedEvent
    {
        public int OrderId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
