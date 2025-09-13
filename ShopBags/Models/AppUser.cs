namespace ShopBags.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        public string Username { get; set; } = "";
        public string Email { get; set; } = "";

        // Lưu hash (không lưu plain text)
        public string PasswordHash { get; set; } = "";

        public UserRole Role { get; set; } = UserRole.Customer;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
