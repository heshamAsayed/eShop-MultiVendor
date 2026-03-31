using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Subscribes
{
    public class UpdateSubscribeDto
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public bool? IsSubscribe { get; set; }
    }
}
