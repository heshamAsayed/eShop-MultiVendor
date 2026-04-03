using SwiftCart.Application.DTOs.Identity.Auth;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Application.Services.Interfaces.Auth.GenerateToken
{
    public interface IJwtProvider
    {
        string GenerateToken(GenerateTokenRequest request);
        Task<bool> RevokeToken(ApplicationUser user, string token);

    }
}
