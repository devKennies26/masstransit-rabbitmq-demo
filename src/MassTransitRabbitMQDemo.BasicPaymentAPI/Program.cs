using MassTransit;
using MassTransitRabbitMQDemo.BasicPaymentAPI.Consumers;
using MassTransitRabbitMQDemo.Shared;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<StockReservedEventConsumer>();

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

        rabbitMqBusFactoryConfigurator.ReceiveEndpoint(RabbitMqSettings.PaymentStockReservedEventQueue,
            e => e.ConfigureConsumer<StockReservedEventConsumer>(context));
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