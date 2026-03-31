using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.WishLists
{
    public class GetWishlistDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public List<GetWishlistProductDto> Products { get; set; } = new();
        public bool IsAvailable { get; set; }
    }
}
