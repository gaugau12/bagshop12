using System.ComponentModel.DataAnnotations;

namespace ShopBags.ViewModels
{
    public class LoginVm
    {
        [Required]
        public string UsernameOrEmail { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }
        public string? ReturnUrl { get; set; }
    }
}
