namespace MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Enums;

public enum OrderStatus : byte
{
    Suspend = 0,
    Failed = 1,
    Completed = 2
}