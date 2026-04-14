using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using eShop.Application.DTOs.Identity.Auth;
using eShop.Application.Services.Interfaces.Auth.GenerateToken;
using eShop.Core.Entities.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace eShop.Infrastructure.Repositories.Authentication
{
    public class JwtProvider : IJwtProvider
    {
        private readonly JwtSettings _jwtSettings;
        public JwtProvider(IOptions<JwtSettings> options)
        {
            _jwtSettings = options.Value;
        }
        public string GenerateToken(GenerateTokenRequest request)
        {
            var claims = CreateClaims(request);
            var token = CreateJwtSecurityToken(claims);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<bool> RevokeToken(ApplicationUser user, string token)
        {
            var refreshToken = user.RefreshTokens.Single(rt => rt.Token == token);

            if (!refreshToken.IsActive)
                return false;
            user.RevokeRefreshToken(token);

            return true;

        }

        private IEnumerable<Claim> CreateClaims(GenerateTokenRequest request)
        {
            var claims = new List<Claim>();

            if (!string.IsNullOrEmpty(request.UserId))
                claims.Add(new Claim(JwtRegisteredClaimNames.Sub, request.UserId));

            if (!string.IsNullOrEmpty(request.Email))
                claims.Add(new Claim(ClaimTypes.Email, request.Email));

            if (!string.IsNullOrEmpty(request.FullName)){
                claims.Add(new Claim("full_name", request.FullName));
                claims.Add(new Claim(ClaimTypes.Name, request.FullName));
            }

            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

            if (request.Roles != null)
            {
                foreach (var role in request.Roles)
                {
                    if (!string.IsNullOrEmpty(role))
                        claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            return claims;
        }

        private JwtSecurityToken CreateJwtSecurityToken(IEnumerable<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                    issuer: _jwtSettings.Issuer,
                    audience: _jwtSettings.Audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
                    signingCredentials: creds
                );

            return token;
        }


    }
}