using MassTransit;
using MassTransitRabbitMQDemo.BasicOrderAPI.Consumers;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess;
using MassTransitRabbitMQDemo.Shared;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<BasicOrderAPIDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql")));

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<StockNotReservedEventConsumer>();
    configurator.AddConsumer<PaymentCompletedEventConsumer>();
    configurator.AddConsumer<PaymentFailedEventConsumer>();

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

        rabbitMqBusFactoryConfigurator.ReceiveEndpoint(RabbitMqSettings.OrderStockNotReservedEventQueue,
            e => e.ConfigureConsumer<StockNotReservedEventConsumer>(context));
        rabbitMqBusFactoryConfigurator.ReceiveEndpoint(RabbitMqSettings.OrderPaymentCompletedEventQueue,
            e => e.ConfigureConsumer<PaymentCompletedEventConsumer>(context));
        rabbitMqBusFactoryConfigurator.ReceiveEndpoint(RabbitMqSettings.OrderPaymentFailedEventQueue,
            e => e.ConfigureConsumer<PaymentFailedEventConsumer>(context));
    });
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();