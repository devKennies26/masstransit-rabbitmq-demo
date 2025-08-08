using System.Net;
using MassTransit;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Entities;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Enums;
using MassTransitRabbitMQDemo.BasicOrderAPI.ViewModels.Orders;
using MassTransitRabbitMQDemo.Shared.Events;
using MassTransitRabbitMQDemo.Shared.Messages;
using Microsoft.AspNetCore.Mvc;

namespace MassTransitRabbitMQDemo.BasicOrderAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BasicOrdersController(
    BasicOrderAPIDbContext _dbContext,
    IPublishEndpoint _publishEndpoint) : ControllerBase
{
    [HttpPost("create")]
    public async Task<IActionResult> CreateOrder(CreateOrderViewModel model)
    {
        #region Database'də sifarişlərin yaradılması

        Order order = new Order
        {
            Id = Guid.NewGuid().ToString(),
            CreatedDate = DateTime.UtcNow,
            BuyerId = Guid.NewGuid().ToString(),
            OrderStatus = OrderStatus.Suspend
        };

        Random random = new Random();
        order.OrderItems = model.OrderItems.Select(oi => new OrderItem()
        {
            Id = Guid.NewGuid().ToString(),
            Count = oi.Count,
            Price = (decimal)(random.NextDouble() * (100 - 10) + 10),
            ProductId = oi.ProductId.ToString()
        }).ToList();

        order.TotalPrice = order.OrderItems.Sum(oi => oi.Price * oi.Count);

        await _dbContext.Orders.AddAsync(order);
        await _dbContext.SaveChangesAsync();

        #endregion

        #region Yaradılan sifarişin event'inin fırladılması

        OrderCreatedEvent orderCreatedEvent = new OrderCreatedEvent()
        {
            Id = order.Id,
            BuyerId = order.BuyerId,
            TotalPrice = order.TotalPrice,
            OrderItem = order.OrderItems.Select(oi => new OrderItemMessage()
            {
                ProductId = oi.ProductId.ToString(),
                Count = oi.Count
            }).ToList()
        };
        await _publishEndpoint.Publish(orderCreatedEvent);

        #endregion

        return Ok(HttpStatusCode.Accepted);
    }
}