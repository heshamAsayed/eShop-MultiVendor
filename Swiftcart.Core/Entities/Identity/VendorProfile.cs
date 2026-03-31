using SwiftCart.Core.Entities.BaseEntities;

namespace SwiftCart.Core.Entities.Identity
{
    public class VendorProfile : IdsEntity
    {
        public string StoreName { get; private set; } = string.Empty;
        public bool IsApproved { get; private set; } = false;
        public DateTime JoinedAt { get; private set; } = DateTime.UtcNow;

        // Navigation Property
        public virtual ApplicationUser User { get; private set; } = null!;

        protected VendorProfile() { }

        public VendorProfile(ApplicationUser user, string storeName) : base()
        {
            if (string.IsNullOrWhiteSpace(storeName))
                throw new ArgumentException("Store name cannot be empty.");

            User = user;
            StoreName = storeName;
            JoinedAt = DateTime.UtcNow;
        }

        // Business Logic: Approval Process
        public void Approve() => IsApproved = true;
        public void Suspend() => IsApproved = false;

        // Business Logic: Update Store Info
        public void UpdateStoreName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("New store name is invalid.");
            StoreName = newName;
        }
    }
}
