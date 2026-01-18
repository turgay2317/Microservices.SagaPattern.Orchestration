using MassTransit;
using Microservices.SagaPattern.Orchestration.Shared.Messages.Stock;
using Microservices.SagaPattern.Orchestration.StockAPI.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Microservices.SagaPattern.Orchestration.StockAPI.Consumers
{
    public class StockRollbackMessageConsumer(StockDbContext dbContext) : IConsumer<StockRollbackMessage>
    {
        public async Task Consume(ConsumeContext<StockRollbackMessage> context)
        {
            var stocks = await dbContext.Stocks
                .Where(x => context.Message.RollbackedItems.Select(y => y.ProductId).Contains(x.ProductId))
                .ToListAsync();

            foreach (var rollback in context.Message.RollbackedItems)
            {
                var stock = stocks.FirstOrDefault(x => x.ProductId == rollback.ProductId);
                stock.Amount += rollback.Amount;
            }

            await dbContext.SaveChangesAsync();
        }
    }
}
