using System.ComponentModel.DataAnnotations;

namespace eShop.Models.Subscribes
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
