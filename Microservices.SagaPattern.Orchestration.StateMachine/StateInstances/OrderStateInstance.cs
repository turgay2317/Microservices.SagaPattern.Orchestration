using MassTransit;

namespace Microservices.SagaPattern.Orchestration.StateMachine.StateInstance
{
    /// <summary>
    /// Represents the state instance for the order in the saga state machine.
    /// This class implements the SagaStateMachineInstance interface and contains
    /// the CorrelationId property to uniquely identify the saga instance.
    /// </summary>
    public class OrderStateInstance : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public decimal Total { get; set; }
        public string CurrentState { get; set; }
    }
}
