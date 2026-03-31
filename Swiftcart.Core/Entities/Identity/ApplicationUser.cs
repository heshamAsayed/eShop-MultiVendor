using Microsoft.AspNetCore.Identity;
using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.WishList;

namespace SwiftCart.Core.Entities.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // Navigation Properties 
    //public virtual ICollection<Order> Orders { get; private set; } = new List<Order>();
    //public virtual ICollection<Review> Reviews { get; private set; } = new List<Review>();
    public virtual VendorProfile? VendorProfile { get; private set; }
    public virtual Cart Cart { get; private set; } = null!;
    public virtual Wishlist Wishlist { get; private set; } = null!;

    protected ApplicationUser() { }

    public ApplicationUser(string email, string fullName)
    {
        UserName = email;
        Email = email;
        FullName = fullName;
        CreatedAt = DateTime.UtcNow;
    }

    // To become a vendor, the user must create a VendorProfile. 
    public void BecomeVendor(string storeName)
    {
        if (VendorProfile != null) throw new InvalidOperationException("User is already a vendor.");
        VendorProfile = new VendorProfile(this, storeName);
    }
}