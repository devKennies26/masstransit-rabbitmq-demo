using MassTransitRabbitMQDemo.Shared.Events.Common;

namespace MassTransitRabbitMQDemo.Shared.Events;

public class PaymentCompletedEvent : IEvent
{
    public string OrderId { get; set; }
}