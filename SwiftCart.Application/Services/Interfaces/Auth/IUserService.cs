using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces.Auth
{
    public interface IUserService
    {
        Task<ServiceResponse<GetUser>> GetCurrentUserAsync();
        Task<ServiceResponse<GetUser>> GetUserByIdAsync(string id);
        Task<ServiceResponse<bool>> UpdateProfileAsync(UpdateUserDto user);
        Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordDto model);

    }
}
