using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.WishLists
{
    public class GetWishlistProductModel
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string ThumbnailUrl { get; set; } = string.Empty;

        public int Stock { get; set; }
    }
}
