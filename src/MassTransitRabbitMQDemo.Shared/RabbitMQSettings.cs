namespace MassTransitRabbitMQDemo.Shared;

public abstract class RabbitMqSettings
{
    public const string StockOrderCreatedEventQueue = "stock:order-created-event-queue";
    public const string PaymentStockReservedEventQueue = "payment:stock-reserved-event-queue";
    public const string OrderStockNotReservedEventQueue = "stock:stock-not-reserved-event-queue";
    public const string OrderPaymentFailedEventQueue = "order:payment-failed-event-queue";
    public const string OrderPaymentCompletedEventQueue = "order:payment-completed-event-queue";
}