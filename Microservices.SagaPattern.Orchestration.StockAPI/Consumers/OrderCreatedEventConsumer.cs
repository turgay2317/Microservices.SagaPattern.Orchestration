using MassTransit;
using Microservices.SagaPattern.Orchestration.Shared.Events.Order;
using Microservices.SagaPattern.Orchestration.Shared.Events.Stock;
using Microservices.SagaPattern.Orchestration.Shared.Settings;
using Microservices.SagaPattern.Orchestration.StockAPI.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Microservices.SagaPattern.Orchestration.StockAPI.Consumers
{
    public class OrderCreatedEventConsumer(StockDbContext dbContext, ISendEndpointProvider provider) : IConsumer<OrderCreatedEvent>
    {
        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            var endpoint = await provider.GetSendEndpoint(new Uri($"queue:{QueuePaths.STATE_MACHINE}"));
            var @event = context.Message;

            foreach (var requestedItem in @event.Items)
            {
                var stock = await dbContext.Stocks
                    .FirstOrDefaultAsync(x => x.ProductId == requestedItem.ProductId);

                if (stock == null || stock.Amount < requestedItem.Amount)
                {
                    StockNotReservedEvent stockNotReservedEvent = new(@event.CorrelationId)
                    {
                        Reason = "Amount is not enough to order"
                    };
                    await endpoint.Send(stockNotReservedEvent);
                    return;
                }
            }

            foreach (var requestedItem in @event.Items)
            {
                var stock = await dbContext.Stocks.FirstAsync(x => x.ProductId == requestedItem.ProductId);
                stock.Amount -= requestedItem.Amount;
            }

            await dbContext.SaveChangesAsync();

            StockReservedEvent stockReservedEvent = new(@event.CorrelationId)
            {
                Items = @event.Items
            };

            await endpoint.Send(stockReservedEvent);
        }
    }
}
