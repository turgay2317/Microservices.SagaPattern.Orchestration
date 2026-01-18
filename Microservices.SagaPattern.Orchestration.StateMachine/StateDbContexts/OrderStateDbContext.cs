using MassTransit.EntityFrameworkCoreIntegration;
using Microservices.SagaPattern.Orchestration.StateMachine.StateMaps;
using Microsoft.EntityFrameworkCore;

namespace Microservices.SagaPattern.Orchestration.StateMachine.StateDbContexts
{
    public class OrderStateDbContext : SagaDbContext
    {
        public OrderStateDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override IEnumerable<ISagaClassMap> Configurations
        {
            get
            {
                yield return new OrderStateMap();
            }
        }
    }
}
