using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.WishLists
{
    /// <summary>New DTO — input for adding a product to the wishlist.</summary>
    public class AddToWishlistDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string ProductId { get; set; } = string.Empty;
    }
}
