using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MassTransitRabbitMQDemo.BasicStockAPI.DataAccess;

public class Stock
{
    [BsonRepresentation(BsonType.String)]
    [BsonElement(Order = 1)]
    public string Id { get; set; }

    [BsonRepresentation(BsonType.String)]
    [BsonElement(Order = 1)]
    public string ProductId { get; set; }

    [BsonRepresentation(BsonType.Int64)]
    [BsonElement(Order = 2)]
    public int Count { get; set; }
}