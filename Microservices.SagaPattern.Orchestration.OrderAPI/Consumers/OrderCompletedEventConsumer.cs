using MassTransit;
using Microservices.SagaPattern.Orchestration.OrderAPI.Domain.Enums;
using Microservices.SagaPattern.Orchestration.OrderAPI.Persistence;
using Microservices.SagaPattern.Orchestration.Shared.Events.Order;

namespace Microservices.SagaPattern.Orchestration.OrderAPI.Consumers
{
    public class OrderCompletedEventConsumer(OrderDbContext dbContext) : IConsumer<OrderCompletedEvent>
    {
        public async Task Consume(ConsumeContext<OrderCompletedEvent> context)
        {
            var order = await dbContext.Orders.FindAsync(context.Message.OrderId);

            if (order == null)
                throw new NullReferenceException("Order not found");

            order.Status = OrderStatus.Completed;
            await dbContext.SaveChangesAsync();
        }
    }
}
