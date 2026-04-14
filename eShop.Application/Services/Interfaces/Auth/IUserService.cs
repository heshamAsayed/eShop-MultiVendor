using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Identity.Users;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Services.Interfaces.Auth
{
    public interface IUserService
    {
        Task<ServiceResponse<GetUser>> GetCurrentUserAsync();
        Task<ServiceResponse<GetUser>> GetUserByIdAsync(string id);
        Task<ServiceResponse<bool>> UpdateProfileAsync(UpdateUserDto user);
        Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordDto model);

    }
}
