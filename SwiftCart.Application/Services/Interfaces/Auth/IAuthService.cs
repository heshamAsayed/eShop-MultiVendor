using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Response;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Response;
using System.Security.Claims;

namespace SwiftCart.Application.Services.Interfaces.Auth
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
