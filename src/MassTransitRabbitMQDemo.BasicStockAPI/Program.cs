using MassTransit;
using MassTransitRabbitMQDemo.BasicStockAPI.Consumers;
using MassTransitRabbitMQDemo.BasicStockAPI.DataAccess;
using MassTransitRabbitMQDemo.BasicStockAPI.Services;
using MassTransitRabbitMQDemo.Shared;
using MongoDB.Driver;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<OrderCreatedEventConsumer>();

    configurator.UsingRabbitMq((context, rabbitMqBusFactoryConfigurator) =>
    {
        IConfiguration configuration = context.GetRequiredService<IConfiguration>();

        IConfigurationSection rabbitMqSettings = configuration.GetSection("RabbitMQ");

        string? host = rabbitMqSettings.GetValue<string>("Host");
        int port = rabbitMqSettings.GetValue<int>("Port");
        string? username = rabbitMqSettings.GetValue<string>("Username");
        string? password = rabbitMqSettings.GetValue<string>("Password");
        string? virtualHost = rabbitMqSettings.GetValue<string>("VirtualHost");

        Uri uri = new Uri($"rabbitmq://{host}:{port}{virtualHost}");

        rabbitMqBusFactoryConfigurator.Host(uri, h =>
        {
            h.Username(username);
            h.Password(password);
        });

        rabbitMqBusFactoryConfigurator.ReceiveEndpoint(
            RabbitMqSettings.StockOrderCreatedEventQueue,
            e => e.ConfigureConsumer<OrderCreatedEventConsumer>(context));
    });
});

builder.Services.AddSingleton<MongoDbService>();

#region MongoDb'ə seed data əlavə etmə

using IServiceScope scope = builder.Services.BuildServiceProvider().CreateScope();
MongoDbService mongoDbService = scope.ServiceProvider.GetRequiredService<MongoDbService>();
IMongoCollection<Stock> collection = mongoDbService.GetCollection<Stock>();

if (!collection.FindSync(s => true).Any())
{
    var stocks = new List<Stock>
    {
        new Stock { Id = Guid.NewGuid().ToString(), ProductId = Guid.NewGuid().ToString(), Count = 25 },
        new Stock { Id = Guid.NewGuid().ToString(), ProductId = Guid.NewGuid().ToString(), Count = 20 },
        new Stock { Id = Guid.NewGuid().ToString(), ProductId = Guid.NewGuid().ToString(), Count = 15 },
        new Stock { Id = Guid.NewGuid().ToString(), ProductId = Guid.NewGuid().ToString(), Count = 10 },
        new Stock { Id = Guid.NewGuid().ToString(), ProductId = Guid.NewGuid().ToString(), Count = 5 }
    };

    await collection.InsertManyAsync(stocks);
    Console.WriteLine("[Stock Seeder] ✅ Initial stock inserted into MongoDB");
}

#endregion

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();