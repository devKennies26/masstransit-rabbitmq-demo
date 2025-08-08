using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess;

public class BasicOrderAPIDbContext : DbContext
{
    public BasicOrderAPIDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
}