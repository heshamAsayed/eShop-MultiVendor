using SwiftCart.Core.Entities.Common;

namespace SwiftCart.Core.Entities.Identity
{
    public class VendorProfile : IdsEntity
    {
        public string StoreName { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;
        /// <summary>When true, the vendor application was rejected (distinct from pending when <see cref="IsApproved"/> is false).</summary>
        public bool IsRejected { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public ApplicationUser User { get; set; }

        // ✅ NEW: خصائص إضافية لـ BecomeVendor flow — nullable لتجنب breaking changes
        public string? Description { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Location { get; set; }

        public VendorProfile() { }

        public VendorProfile(ApplicationUser user, string storeName) : base()
        {
            if (string.IsNullOrWhiteSpace(storeName))
                throw new ArgumentException("Store name cannot be empty.");

            User = user;
            Id = user.Id;
            StoreName = storeName;
            JoinedAt = DateTime.UtcNow;
        }

        public void Approve() => IsApproved = true;
        public void Suspend() => IsApproved = false;

        public void UpdateStoreName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Store name cannot be empty.");
            StoreName = newName;
        }
    }
}
