using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Subscribes
{
    public class UpdateSubscribeModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public bool? IsSubscribe { get; set; }
    }
}
