using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Enums;

namespace MassTransitRabbitMQDemo.BasicOrderAPI.DataAccess.Entities
{
    public class Order
    {
        [Key] public string Id { get; set; }

        [Required] public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Required] public string BuyerId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Required] public OrderStatus OrderStatus { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}