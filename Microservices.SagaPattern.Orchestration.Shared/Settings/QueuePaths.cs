namespace Microservices.SagaPattern.Orchestration.Shared.Settings
{
    public static class QueuePaths
    {
        public const string STATE_MACHINE = "state-machine-queue";
        public const string ORDER_CREATED_EVENT = "order-created-event-queue";
        public const string ORDER_COMPLETED_EVENT = "order-completed-event-queue";
        public const string ORDER_FAILED_EVENT = "order-failed-event-queue";
        public const string STOCK_ROLLBACK_MESSAGE = "stock-rollback-message-queue";
        public const string PAYMENT_STARTED_EVENT = "payment-started-event-queue";
    }
}
