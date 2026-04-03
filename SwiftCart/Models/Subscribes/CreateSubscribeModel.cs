using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Subscribes
{
    public class CreateSubscribeModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? UserId { get; set; }

        public string? CategoryId { get; set; }
    }
}
