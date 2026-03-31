using SwiftCart.Application.DTOs.Identity.Vendor;

namespace SwiftCart.Application.DTOs.Identity
{
    public record GetUser(
        string Id,
        string FullName,
        string Email,
        string UserName,
        string? PhoneNumber,
        VendorProfileDto? Vendor
        );
}
