using eShop.Application.DTOs.Identity.Vendor;
using eShop.Application.DTOs.Carts;
using eShop.Application.DTOs.Identity.Vendor;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.WishLists;

namespace eShop.Application.DTOs.Identity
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
