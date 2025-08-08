using MassTransit;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Entities;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Enums;
using MassTransitRabbitMQDemo.Shared.Events;
using Microsoft.EntityFrameworkCore;

namespace MassTransitRabbitMQDemo.BasicOrderAPI.Consumers;

public class StockNotReservedEventConsumer : IConsumer<StockNotReservedEvent>
{
    private readonly BasicOrderAPIDbContext _dbContext;

    public StockNotReservedEventConsumer(BasicOrderAPIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Consume(ConsumeContext<StockNotReservedEvent> context)
    {
        Order order = (await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == context.Message.OrderId))!;
        order.OrderStatus = OrderStatus.Failed;
        await _dbContext.SaveChangesAsync();

        Console.WriteLine($"Order {order.Id} status updated to failed.");
    }
}