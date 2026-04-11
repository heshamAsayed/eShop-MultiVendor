namespace SwiftCart.Application.DTOs.Identity.Vendor
{
    public record VendorProfileDto(
        string Id,
        string StoreName,
        bool IsApproved,
        bool IsRejected,
        DateTime JoinedAt,
        string? Description,
        string? PhoneNumber,
        string? Location
     );
}
