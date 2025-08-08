using MassTransitRabbitMQDemo.Shared.Events.Common;
using MassTransitRabbitMQDemo.Shared.Messages;

namespace MassTransitRabbitMQDemo.Shared.Events;

public class OrderCreatedEvent : IEvent
{
    public string Id { get; set; }

    public string BuyerId { get; set; }

    public decimal TotalPrice { get; set; }

    public List<OrderItemMessage> OrderItem { get; set; }
}