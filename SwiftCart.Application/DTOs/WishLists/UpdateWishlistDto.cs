using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.WishLists
{
    public class UpdateWishlistDto
    {
        [Required]
        public string WishlistId { get; set; } = string.Empty;

        [Required]
        public string ProductId { get; set; } = string.Empty;
    }
}
