using MassTransitRabbitMQDemo.Shared.Events.Common;

namespace MassTransitRabbitMQDemo.Shared.Events;

public class StockReservedEvent : IEvent
{
    public string OrderId { get; set; }
    public string BuyerId { get; set; }
    public decimal TotalPrice { get; set; }
}