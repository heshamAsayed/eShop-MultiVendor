using eShop.Application.DTOs.Identity.Auth;
using eShop.Core.Entities.Identity;

namespace eShop.Application.Services.Interfaces.Auth.GenerateToken
{
    public interface IJwtProvider
    {
        string GenerateToken(GenerateTokenRequest request);
        Task<bool> RevokeToken(ApplicationUser user, string token);

    }
}
