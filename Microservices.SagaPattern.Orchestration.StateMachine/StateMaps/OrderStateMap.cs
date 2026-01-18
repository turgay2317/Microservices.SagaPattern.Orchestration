using MassTransit;
using Microservices.SagaPattern.Orchestration.StateMachine.StateInstance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Microservices.SagaPattern.Orchestration.StateMachine.StateMaps
{
    public class OrderStateMap : SagaClassMap<OrderStateInstance>
    {
        protected override void Configure(EntityTypeBuilder<OrderStateInstance> entity, ModelBuilder model)
        {
            entity.Property(x => x.CustomerId).IsRequired();
            entity.Property(x => x.OrderId).IsRequired();
            entity.Property(x => x.Total).HasDefaultValue(0);
        }
    }
}
