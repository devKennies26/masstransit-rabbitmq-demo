namespace MassTransitRabbitMQDemo.BasicOrderAPI.ViewModels.Orders;

public class CreateOrderViewModel
{
    public string BuyerId { get; set; }

    public List<CreateOrderItemViewModel> OrderItems { get; set; }
}