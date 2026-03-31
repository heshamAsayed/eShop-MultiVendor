using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Subscribes
{
    public class CreateSubscribeDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? UserId { get; set; }

        public string? CategoryId { get; set; }
    }
}
