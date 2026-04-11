namespace SwiftCart.Application.DTOs.Identity
{
    public class ProfileSummaryDto
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public int CartItemsCount { get; set; }
        public int WishlistItemsCount { get; set; }

        /// <summary>True when the user has a vendor profile row.</summary>
        public bool HasVendorProfile { get; set; }

        public bool VendorIsApproved { get; set; }
        public bool VendorIsRejected { get; set; }

        /// <summary>Approved vendor (can use vendor dashboard).</summary>
        public bool IsVendor { get; set; }
    }
}
