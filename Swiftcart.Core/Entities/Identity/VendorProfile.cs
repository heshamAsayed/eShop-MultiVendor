using SwiftCart.Core.Entities.Common;

namespace SwiftCart.Core.Entities.Identity
{
    public class VendorProfile : IdsEntity
    {
        public string StoreName { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public ApplicationUser User { get; set; }

        public VendorProfile() { }

        public VendorProfile(ApplicationUser user, string storeName) : base()
        {
            if (string.IsNullOrWhiteSpace(storeName))
                throw new ArgumentException("Store name cannot be empty.");

            User = user;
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
