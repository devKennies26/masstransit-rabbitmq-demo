using MassTransit;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Entities;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Enums;
using MassTransitRabbitMQDemo.Shared.Events;
using Microsoft.EntityFrameworkCore;

namespace MassTransitRabbitMQDemo.BasicOrderAPI.Consumers;

public class PaymentCompletedEventConsumer : IConsumer<PaymentCompletedEvent>
{
    private readonly BasicOrderAPIDbContext _dbContext;

    public PaymentCompletedEventConsumer(BasicOrderAPIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        Order order = (await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == context.Message.OrderId))!;
        order.OrderStatus = OrderStatus.Completed;
        await _dbContext.SaveChangesAsync();

        Console.WriteLine("Order {order.Id} status updated to succeed.");
    }
}