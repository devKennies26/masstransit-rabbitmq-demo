namespace MassTransitRabbitMQDemo.Shared.Events;

public class StockNotReservedEvent
{
    public string BuyerId { get; set; }
    public string OrderId { get; set; }
    public string Info { get; set; }
}