using Microsoft.AspNetCore.Identity;
using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Orders;
using SwiftCart.Core.Entities.Products.Comments;
using SwiftCart.Core.Entities.WishList;

namespace SwiftCart.Core.Entities.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties 
    public virtual ICollection<Order> Orders { get; set; }
    public virtual ICollection<Review> Reviews { get; set; }
    public virtual VendorProfile? VendorProfile { get; set; } = null;
    public virtual Cart Cart { get; set; }
    public virtual Wishlist Wishlist { get; set; }
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; }

    protected ApplicationUser() { }

    public ApplicationUser(string email, string fullName)
    {
        UserName = email;
        Email = email;
        FullName = fullName;
        CreatedAt = DateTime.UtcNow;
        Cart = new Cart(this);
        Wishlist = new Wishlist(this);
        Orders = new List<Order>();
        Reviews = new List<Review>();
    }


    // To become a vendor, the user must create a VendorProfile. 
    public void BecomeVendor(string storeName)
    {
        if (VendorProfile != null) throw new InvalidOperationException("User is already a vendor.");
        VendorProfile = new VendorProfile(this, storeName);
    }

    // Add a Refresh Token 
    public void AddRefreshToken(string token, int days)
    {
        RefreshTokens.Add(new RefreshToken
        {
            Token = token,
            Expires = DateTime.UtcNow.AddDays(days),
            Created = DateTime.UtcNow
        });
    }


    public void RevokeRefreshToken(string token)
    {
        var refreshToken = RefreshTokens.SingleOrDefault(rt => rt.Token == token);
        if (refreshToken != null && refreshToken.IsActive)
        {
            refreshToken.Revoked = DateTime.UtcNow;
        }
    }
}