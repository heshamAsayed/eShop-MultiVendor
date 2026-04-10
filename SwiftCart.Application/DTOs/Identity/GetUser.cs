using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.WishLists;

namespace SwiftCart.Application.DTOs.Identity
{
    public class GetUser
    {
        // Basic User Information
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }

        // Cart Information
        public GetCartDto? Cart { get; set; }

        // Wishlist Information
        public GetWishlistDto? Wishlist { get; set; }

        // Orders Information
        public List<GetOrderDto>? Orders { get; set; } = new();

        // Vendor Profile (if user is a vendor)
        public VendorProfileDto? VendorProfile { get; set; }
    }
}
