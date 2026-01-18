using Microservices.SagaPattern.Orchestration.StockAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Microservices.SagaPattern.Orchestration.StockAPI.Persistence
{
    public class StockDbContext : DbContext
    {
        public StockDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Stock> Stocks { get; set; }
    }
}
