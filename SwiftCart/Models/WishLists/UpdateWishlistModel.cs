using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.WishLists
{
    public class UpdateWishlistModel
    {
        [Required]
        public string WishlistId { get; set; } = string.Empty;

        [Required]
        public string ProductId { get; set; } = string.Empty;
    }
}
