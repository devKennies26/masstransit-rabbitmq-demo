using MassTransit;
using MassTransitRabbitMQDemo.Shared.Events;

namespace MassTransitRabbitMQDemo.BasicPaymentAPI.Consumers;

public class StockReservedEventConsumer : IConsumer<StockReservedEvent>
{
    private IPublishEndpoint _publishEndpoint;

    public StockReservedEventConsumer(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public Task Consume(ConsumeContext<StockReservedEvent> context)
    {
        #region Ödəmə işləmləri uğurlu olduğu zaman

        PaymentCompletedEvent paymentCompletedEvent = new PaymentCompletedEvent()
        {
            OrderId = context.Message.OrderId
        };
        _publishEndpoint.Publish(paymentCompletedEvent);

        #endregion

        #region Ödəmə işləmləri uğurlu olmadığı zaman

        PaymentFailedEvent paymentFailedEvent = new PaymentFailedEvent()
        {
            OrderId = context.Message.OrderId,
            Info = "Payment operation was denied."
        };
        _publishEndpoint.Publish(paymentCompletedEvent);

        #endregion

        return Task.CompletedTask;
    }
}