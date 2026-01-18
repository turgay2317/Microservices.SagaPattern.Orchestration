using Microservices.SagaPattern.Orchestration.OrderAPI.Domain.Enums;

namespace Microservices.SagaPattern.Orchestration.OrderAPI.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<OrderItem> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Price * x.Amount);
    }
}
