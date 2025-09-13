using System.ComponentModel.DataAnnotations;
using ShopBags.Models;

namespace ShopBags.ViewModels
{
    public class CheckoutVm
    {
        [Required, MaxLength(100)]
        public string CustomerName { get; set; } = "";

        [Required, MaxLength(20)]
        public string Phone { get; set; } = "";

        [Required, MaxLength(250)]
        public string Address { get; set; } = "";

        [MaxLength(250)]
        public string? Note { get; set; }

        public List<CartItem> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Price * x.Quantity);
    }
}
