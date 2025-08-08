using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Entities
{
    public class OrderItem
    {
        [Key] public string Id { get; set; }

        [Required] public string OrderId { get; set; }

        [Required] public string ProductId { get; set; }

        [Required] public int Count { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [ForeignKey(nameof(OrderId))] public Order Order { get; set; } = null!;
    }
}