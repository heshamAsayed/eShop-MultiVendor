using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Identity
{
    public class AuthResponse
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Token { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public bool IsSuccess { get; set; }

        public string? Message { get; set; }
    }
}
