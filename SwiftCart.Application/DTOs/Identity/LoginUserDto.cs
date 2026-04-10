using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Identity
{
    public class LoginUserDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = false;
        //public string Token { get; set; } = string.Empty;
    }
}
