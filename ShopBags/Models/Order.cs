using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopBags.Models
{
    public class Order
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string CustomerName { get; set; } = "";

        [MaxLength(20)]
        public string Phone { get; set; } = "";

        [MaxLength(250)]
        public string Address { get; set; } = "";

        [MaxLength(250)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public int? UserId { get; set; }         // nếu có đăng nhập
        public AppUser? User { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        [NotMapped]
        public decimal Total => Items.Sum(i => i.Price * i.Quantity);
    }
}
