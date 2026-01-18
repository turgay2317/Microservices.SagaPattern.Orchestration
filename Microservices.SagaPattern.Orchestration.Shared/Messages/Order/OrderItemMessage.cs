namespace Microservices.SagaPattern.Orchestration.Shared.Messages.Order
{
    /// <summary>
    /// Sipariş edilen ürün detaylarını taşır.
    /// </summary> 
    public class OrderItemMessage
    {
        public int ProductId { get; set; }
        public int Amount { get; set; }
        public decimal Price { get; set; }
    }
}
