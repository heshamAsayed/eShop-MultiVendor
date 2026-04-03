using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.WishLists
{
    public class GetWishlistModel
    {
        public string Id { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public List<GetWishlistProductModel> Products { get; set; } = new();

        public bool IsAvailable { get; set; }
    }
}
