using MongoDB.Driver;

namespace MassTransitRabbitMQDemo.BasicStockAPI.Services;

public class MongoDbService
{
    private readonly IMongoDatabase _database;

    public MongoDbService(IConfiguration configuration)
    {
        MongoClient client = new MongoClient(configuration.GetConnectionString("MongoDb"));
        _database = client.GetDatabase("MassTransitRabbitMQDemo-BasicStockDb");
    }

    public IMongoCollection<T> GetCollection<T>() => _database.GetCollection<T>(typeof(T).Name.ToLowerInvariant());
}