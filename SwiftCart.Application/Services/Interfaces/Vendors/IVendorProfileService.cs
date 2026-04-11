using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces.Vendors
{
    public interface IVendorProfileService
    {
        Task<ServiceResponse<VendorProfileDto>> CreateVendorProfileAsync(string userId, CreateVendorProfileDto profileDto);
        Task<ServiceResponse<VendorProfileDto>> GetVendorProfileByIdAsync(string vendorId);
        Task<ServiceResponse<VendorProfileDto>> GetVendorProfileByUserIdAsync(string userId);
        Task<ServiceResponse<IEnumerable<VendorProfileDto>>> GetAllVendorProfilesAsync();
        Task<ServiceResponse<IEnumerable<VendorProfileDto>>> GetApprovedVendorsAsync();
        Task<ServiceResponse<VendorProfileDto>> UpdateVendorProfileAsync(string vendorId, UpdateVendorProfileDto profileDto);
        Task<ServiceResponse<bool>> ApproveVendorAsync(string vendorId);
        Task<ServiceResponse<bool>> RejectVendorAsync(string vendorId);
        Task<ServiceResponse<bool>> DeleteVendorProfileAsync(string vendorId);

        // ✅ NEW: BecomeVendor Flow
        Task<ServiceResponse<VendorProfileDto>> BecomeVendorAsync(string userId, BecomeVendorDto dto);
    }
}
