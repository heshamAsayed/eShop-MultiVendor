using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Identity.Response;
using eShop.Application.DTOs.Identity.Users;
using eShop.Application.DTOs.Response;
using System.Security.Claims;

namespace eShop.Application.Services.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<ServiceResponse<AuthResponse>> RegisterAsync(RegisterDto user);
        Task<ServiceResponse<AuthResponse>> LoginAsync(LoginUserDto user);
        Task<ServiceResponse<AuthResponse>> RefreshTokenAsync(string refreshToken);
        Task<ServiceResponse<bool>> ResetPassword(ResetPasswordDto model);
        Task<bool> SignInAsync(LoginUserDto model);
        bool SignOutAsync();
        bool IsSignedIn(ClaimsPrincipal model);

    }
}
