using AutoMapper;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Vendors;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.Vendors
{
    public class VendorProfileService(IUnitOfWork _unitOfWork, IMapper _mapper) : IVendorProfileService
    {
        public async Task<ServiceResponse<VendorProfileDto>> CreateVendorProfileAsync(string userId, CreateVendorProfileDto profileDto)
        {
            try
            {
                var user = await _unitOfWork.users.GetByIDAsync(userId);
                if (user == null)
                    return ServiceResponse<VendorProfileDto>.Failure("User not found");

                if (user.VendorProfile != null)
                    return ServiceResponse<VendorProfileDto>.Failure("User already has a vendor profile");

                user.BecomeVendor(profileDto.StoreName);
                _unitOfWork.users.UpdateAsync(user);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<VendorProfileDto>.Success(_mapper.Map<VendorProfileDto>(user.VendorProfile), "Vendor profile created successfully");

                return ServiceResponse<VendorProfileDto>.Failure("Failed to create vendor profile");
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorProfileDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<VendorProfileDto>> GetVendorProfileByIdAsync(string vendorId)
        {
            try
            {
                var vendors = await _unitOfWork.VendorProfiles.GetAllWithIncludesAsync(v => v.User);
                var vendor = vendors?.FirstOrDefault(v => v.User.Id == vendorId);
                if (vendor == null)
                    return ServiceResponse<VendorProfileDto>.Failure("Vendor profile not found");

                return ServiceResponse<VendorProfileDto>.Success(_mapper.Map<VendorProfileDto>(vendor));
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorProfileDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<VendorProfileDto>> GetVendorProfileByUserIdAsync(string userId)
        {
            try
            {
                var vendors = await _unitOfWork.VendorProfiles.GetAllWithIncludesAsync(v => v.User);
                var vendor = vendors?.FirstOrDefault(v => v.User.Id == userId);

                if (vendor == null)
                    return ServiceResponse<VendorProfileDto>.Failure("Vendor profile not found");

                return ServiceResponse<VendorProfileDto>.Success(_mapper.Map<VendorProfileDto>(vendor));
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorProfileDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<VendorProfileDto>>> GetAllVendorProfilesAsync()
        {
            try
            {
                var vendors = await _unitOfWork.VendorProfiles.GetAllWithIncludesAsync(v => v.User);
                if (vendors == null || !vendors.Any())
                    return ServiceResponse<IEnumerable<VendorProfileDto>>.Success(new List<VendorProfileDto>(), "No vendors found");

                return ServiceResponse<IEnumerable<VendorProfileDto>>.Success(
                    _mapper.Map<IEnumerable<VendorProfileDto>>(vendors),
                    "All vendors retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<VendorProfileDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<VendorProfileDto>>> GetApprovedVendorsAsync()
        {
            try
            {
                var allVendors = await _unitOfWork.VendorProfiles.GetAllWithIncludesAsync(v => v.User);
                var approvedVendors = allVendors?
                    .Where(v => v.IsApproved)
                    .ToList() ?? new List<VendorProfile>();

                if (!approvedVendors.Any())
                    return ServiceResponse<IEnumerable<VendorProfileDto>>.Success(new List<VendorProfileDto>(), "No approved vendors found");

                return ServiceResponse<IEnumerable<VendorProfileDto>>.Success(
                    _mapper.Map<IEnumerable<VendorProfileDto>>(approvedVendors),
                    "Approved vendors retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<VendorProfileDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<VendorProfileDto>> UpdateVendorProfileAsync(string vendorId, UpdateVendorProfileDto profileDto)
        {
            try
            {
                var vendors = await _unitOfWork.VendorProfiles.GetAllWithIncludesAsync(v => v.User);
                var vendor = vendors?.FirstOrDefault(v => v.Id == vendorId);
                if (vendor == null)
                    return ServiceResponse<VendorProfileDto>.Failure("Vendor profile not found");

                vendor.StoreName = profileDto.StoreName ?? vendor.StoreName;

                _unitOfWork.VendorProfiles.UpdateAsync(vendor);
                await _unitOfWork.CommitChangeAsync();

                return ServiceResponse<VendorProfileDto>.Success(_mapper.Map<VendorProfileDto>(vendor), "Vendor profile updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorProfileDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> ApproveVendorAsync(string vendorId)
        {
            try
            {
                var vendor = await _unitOfWork.VendorProfiles.GetByIDAsync(vendorId);
                if (vendor == null)
                    return ServiceResponse<bool>.Failure("Vendor profile not found");

                vendor.IsApproved = true;
                _unitOfWork.VendorProfiles.UpdateAsync(vendor);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Vendor approved successfully")
                    : ServiceResponse<bool>.Failure("Failed to approve vendor");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> RejectVendorAsync(string vendorId)
        {
            try
            {
                var vendor = await _unitOfWork.VendorProfiles.GetByIDAsync(vendorId);
                if (vendor == null)
                    return ServiceResponse<bool>.Failure("Vendor profile not found");

                vendor.IsApproved = false;
                _unitOfWork.VendorProfiles.UpdateAsync(vendor);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Vendor rejected")
                    : ServiceResponse<bool>.Failure("Failed to reject vendor");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteVendorProfileAsync(string vendorId)
        {
            try
            {
                var vendor = await _unitOfWork.VendorProfiles.GetByIDAsync(vendorId);
                if (vendor == null)
                    return ServiceResponse<bool>.Failure("Vendor profile not found");

                await _unitOfWork.VendorProfiles.DeleteByIdAsync(vendorId);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Vendor profile deleted successfully")
                    : ServiceResponse<bool>.Failure("Failed to delete vendor profile");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }

        // ✅ NEW: BecomeVendor Flow
        public async Task<ServiceResponse<VendorProfileDto>> BecomeVendorAsync(string userId, BecomeVendorDto dto)
        {
            try
            {
                var existingVendor = await _unitOfWork.VendorProfiles.GetByIDAsync(userId);
                if (existingVendor != null)
                    return ServiceResponse<VendorProfileDto>.Success(_mapper.Map<VendorProfileDto>(existingVendor), "أنت بالفعل بائع");

                var user = await _unitOfWork.users.GetByIDAsync(userId);
                if (user == null)
                    return ServiceResponse<VendorProfileDto>.Failure("User not found");

                // استخدم الـ Method الأصلية لإنشاء الـ VendorProfile
                user.BecomeVendor(dto.StoreName);
                
                // إضافة البيانات الجديدة
                user.VendorProfile.Description = dto.Description;
                user.VendorProfile.PhoneNumber = dto.PhoneNumber;
                user.VendorProfile.Location = dto.Location;

                _unitOfWork.users.UpdateAsync(user);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<VendorProfileDto>.Success(_mapper.Map<VendorProfileDto>(user.VendorProfile), "تم ترقيتك لبائع بنجاح");

                return ServiceResponse<VendorProfileDto>.Failure("Failed to become a vendor");
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorProfileDto>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
