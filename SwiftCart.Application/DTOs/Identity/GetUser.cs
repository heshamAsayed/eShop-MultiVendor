using SwiftCart.Application.DTOs.Identity.Vendor;

namespace SwiftCart.Application.DTOs.Identity
{
    public class GetUser
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string? PhoneNumber { get; set; }
        public string CartId { get; set; }
        public string WishlistId { get; set; }
        public bool IsVendor { get; set; }
        public string? VendorStoreName { get; set; }

        public GetUser() { }
    }
}