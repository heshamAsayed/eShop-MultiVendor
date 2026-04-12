using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.WishLists
{
    public class CreateWishlistDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public List<string> ProductIds { get; set; } = new();
        public string ProductId { get; set; } = string.Empty;
    }
}
