using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Interfaces;
using System.Security.Claims;

namespace SwiftCart.Application.Services.Implementation.Auth
{
    public class UserService(
        UserManager<ApplicationUser> _userManager,
        IHttpContextAccessor _httpContextAccessor,
        IMapper _mapper,
        IUnitOfWork _unitOfWork
        ) : IUserService
    {
        private string GetUserById() =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? string.Empty;

        public async Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordDto model)
        {
            var userID = GetUserById();
            var user = await _userManager.FindByIdAsync(userID);
            if (user == null)
                return ServiceResponse<bool>.Failure("User not found");

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            return result.Succeeded
                ? ServiceResponse<bool>.Success(true, "Password changed successfully")
                : ServiceResponse<bool>.Failure("Failed to change password", result.Errors.Select(e => e.Description).ToList());

        }


        public async Task<ServiceResponse<GetUser>> GetCurrentUserAsync()
        {
            var userID = GetUserById();
            return await GetUserByIdAsync(userID);
        }

        public async Task<ServiceResponse<GetUser>> GetUserByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return ServiceResponse<GetUser>.Failure("User not found");

            // ✅ استخدام GetUserWithCartAsync من UnitOfWork لتحميل جميع العلاقات
            var user = await _unitOfWork.GetUserWithCartAsync(id);
            if (user == null)
                return ServiceResponse<GetUser>.Failure("User not found");

            return ServiceResponse<GetUser>.Success(_mapper.Map<GetUser>(user));
        }

        public async Task<ServiceResponse<bool>> UpdateProfileAsync(UpdateUserDto model)
        {
            var userID = GetUserById();
            var user = await _userManager.FindByIdAsync(userID);
            if (user == null)
                return ServiceResponse<bool>.Failure("User not found");

            _mapper.Map(model, user);
            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded
                ? ServiceResponse<bool>.Success(true, "Profile updated successfully")
                : ServiceResponse<bool>.Failure("Failed to update profile", result.Errors.Select(e => e.Description).ToList());


        }
    }
}
