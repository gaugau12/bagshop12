using System.ComponentModel.DataAnnotations;

namespace ShopBags.ViewModels
{
    public class RegisterVm
    {
        [Required, MinLength(3), MaxLength(30)]
        public string Username { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, MinLength(6)]
        public string Password { get; set; } = "";

        [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string ConfirmPassword { get; set; } = "";
    }
}
