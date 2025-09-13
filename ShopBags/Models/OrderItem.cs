using System.ComponentModel.DataAnnotations;

namespace ShopBags.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = default!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        [MaxLength(200)]
        public string ProductName { get; set; } = "";

        [MaxLength(300)]
        public string? ImageUrl { get; set; }

        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
