using System.ComponentModel.DataAnnotations;

namespace eShop.Models.WishLists
{
    public class CreateWishlistModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public List<string> ProductIds { get; set; } = new();
    }
}
