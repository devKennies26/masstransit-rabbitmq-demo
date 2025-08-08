using MassTransit;
using MassTransitRabbitMQDemo.BasicStockAPI.DataAccess;
using MassTransitRabbitMQDemo.BasicStockAPI.Services;
using MassTransitRabbitMQDemo.Shared;
using MassTransitRabbitMQDemo.Shared.Events;
using MassTransitRabbitMQDemo.Shared.Messages;
using MongoDB.Driver;

namespace MassTransitRabbitMQDemo.BasicStockAPI.Consumers;

public class OrderCreatedEventConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly IMongoCollection<Stock> _stockCollection;
    private readonly IPublishEndpoint  _publishEndpoint;
    private readonly ISendEndpointProvider _sendEndpointProvider;

    public OrderCreatedEventConsumer(MongoDbService mongoDbService, IPublishEndpoint publishEndpoint, ISendEndpointProvider sendEndpointProvider)
    {
        _publishEndpoint = publishEndpoint;
        _sendEndpointProvider = sendEndpointProvider;
        _stockCollection = mongoDbService.GetCollection<Stock>();
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        Console.WriteLine($"[OrderCreatedEventConsumer] Received new order event. OrderId: {context.Message.Id}");
        Console.WriteLine($"[OrderCreatedEventConsumer] Total items in order: {context.Message.OrderItem.Count}");

        List<bool> stockResult = new List<bool>();

        foreach (OrderItemMessage orderItem in context.Message.OrderItem)
        {
            Console.WriteLine(
                $"[Stock Check] Checking stock for ProductId: {orderItem.ProductId}, Requested Count: {orderItem.Count}");

            bool isAvailable = await (await _stockCollection.FindAsync(st =>
                st.ProductId == orderItem.ProductId && st.Count >= orderItem.Count)).AnyAsync();

            Console.WriteLine(isAvailable
                ? $"[Stock Check] ✅ Stock available for ProductId: {orderItem.ProductId}"
                : $"[Stock Check] ❌ Insufficient stock for ProductId: {orderItem.ProductId}");

            stockResult.Add(isAvailable);
        }

        if (stockResult.TrueForAll(sr => sr))
        {
            Console.WriteLine("[Stock Update] All items have sufficient stock. Proceeding with stock deduction...");

            foreach (OrderItemMessage orderItem in context.Message.OrderItem)
            {
                Stock stock = await (await _stockCollection.FindAsync(sr => sr.ProductId == orderItem.ProductId))
                    .FirstOrDefaultAsync();

                Console.WriteLine(
                    $"[Stock Update] Deducting {orderItem.Count} units from ProductId: {orderItem.ProductId} (Previous Count: {stock.Count})");

                stock.Count -= orderItem.Count;

                await _stockCollection.FindOneAndReplaceAsync(s => s.ProductId == orderItem.ProductId, stock);

                Console.WriteLine(
                    $"[Stock Update] New stock count for ProductId: {orderItem.ProductId} is {stock.Count}");
            }

            StockReservedEvent stockReservedEvent = new StockReservedEvent()
            {
                OrderId = context.Message.Id,
                BuyerId = context.Message.BuyerId,
                TotalPrice = context.Message.TotalPrice
            };
            ISendEndpoint sendEndpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMqSettings.PaymentStockReservedEventQueue}"));
            await sendEndpoint.Send(stockReservedEvent);

            Console.WriteLine("[OrderCreatedEventConsumer] ✅ Stock successfully updated for all items.");
        }
        else
        {
            Console.WriteLine("[OrderCreatedEventConsumer] ❌ Order could not be fulfilled due to insufficient stock.");

            StockNotReservedEvent stockNotReservedEvent = new StockNotReservedEvent()
            {
                OrderId = context.Message.Id,
                BuyerId = context.Message.BuyerId,
                Info = "Order could not be fulfilled due to insufficient stock."
            };

            await _publishEndpoint.Publish(stockNotReservedEvent);
        }
    }
}