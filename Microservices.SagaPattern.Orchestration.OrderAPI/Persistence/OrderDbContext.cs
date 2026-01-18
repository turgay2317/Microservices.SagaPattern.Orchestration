using Microservices.SagaPattern.Orchestration.OrderAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Microservices.SagaPattern.Orchestration.OrderAPI.Persistence
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}
