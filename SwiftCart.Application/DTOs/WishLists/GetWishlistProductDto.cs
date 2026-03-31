using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.WishLists
{
    public class GetWishlistProductDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ThumbnailUrl { get; set; } = string.Empty;
        public int Stock { get; set; }
    }
}
