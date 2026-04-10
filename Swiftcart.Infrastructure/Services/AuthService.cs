using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Auth;
using SwiftCart.Application.DTOs.Identity.Response;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.Auth.GenerateToken;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Infrastructure.Persistence;
using System.Security.Claims;

namespace SwiftCart.Infrastructure.Services
{
    public class AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtProvider jwtProvider,
        IMapper mapper,
        IConfiguration config,
        AppDBContext dbContext) : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly IJwtProvider _jwtProvider = jwtProvider;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly AppDBContext _dbContext = dbContext;


        public bool IsSignedIn(ClaimsPrincipal model)
        {
            return _signInManager.IsSignedIn(model);
        }
        public async Task<ServiceResponse<AuthResponse>> LoginAsync(LoginUserDto user)
        {
            var existUser = await _userManager.FindByEmailAsync(user.Email);
            if (existUser == null ||
                        !await _userManager.CheckPasswordAsync(existUser, user.Password))

                return ServiceResponse<AuthResponse>.Failure("Invalid email or password.");

            return await GenerateAuthResponse(existUser);
        }

        public async Task<ServiceResponse<AuthResponse>> RefreshTokenAsync(string refreshToken)
        {
            var user = _userManager.Users.FirstOrDefault(
                u => u.RefreshTokens.Any(rf => rf.Token == refreshToken && rf.IsActive));

            if (user == null)
                return ServiceResponse<AuthResponse>.Failure("Invalid or expired refresh token.");


            var result = _jwtProvider.RevokeToken(user, refreshToken);

            return result.Result ? await GenerateAuthResponse(user) :
                ServiceResponse<AuthResponse>.Failure("Failed to revoke token");
        }

        public async Task<ServiceResponse<AuthResponse>> RegisterAsync(RegisterDto user)
        {
            if (await _userManager.FindByEmailAsync(user.Email) != null)
                return ServiceResponse<AuthResponse>.Failure("Email is already registered.");

            var newUser = _mapper.Map<ApplicationUser>(user);
            var result = await _userManager.CreateAsync(newUser, user.Password);

            if (!result.Succeeded)
                return ServiceResponse<AuthResponse>.Failure("Registration failed.", result.Errors.Select(e => e.Description).ToList());

            await _userManager.AddToRoleAsync(newUser, "Customer");
            return await GenerateAuthResponse(newUser);
        }


        public async Task<ServiceResponse<bool>> ResetPassword(ResetPasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return ServiceResponse<bool>.Failure("User not found.");

            var result = await _userManager.ResetPasswordAsync(user, model.token, model.NewPassword);
            return result.Succeeded
                ? ServiceResponse<bool>.Success(true, "Password reset successful.")
                : ServiceResponse<bool>.Failure("Password reset failed.", result.Errors.Select(e => e.Description).ToList());
        }

        public async Task<bool> SignInAsync(LoginUserDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) throw new Exception("User not found");
            var result = await _signInManager.PasswordSignInAsync
                 (model.Email, model.Password, model.RememberMe, false);

            return result.Succeeded;
        }

        public bool SignOutAsync()
        {
            var result = _signInManager.SignOutAsync();
            return result.IsCompletedSuccessfully ? true : false;
        }



        // Helper Method
        private async Task<ServiceResponse<AuthResponse>> GenerateAuthResponse(ApplicationUser newUser)
        {
            var roles = await _userManager.GetRolesAsync(newUser);
            var JwtToken = _jwtProvider.GenerateToken(_mapper.Map<GenerateTokenRequest>(newUser));

            // Generate Random Refresh Token 
            var refreshToken = Guid.NewGuid().ToString();
            newUser.AddRefreshToken(refreshToken, 7);

            // استخدم DbContext مباشرة لتجنب الـ Split Query Timeout
            _dbContext.Update(newUser);
            await _dbContext.SaveChangesAsync();

            return ServiceResponse<AuthResponse>.Success(new AuthResponse
            {
                IsAuthenticated = true,
                Token = JwtToken,
                ExpiresOn = DateTime.UtcNow.AddMinutes(15),
                RefreshToken = refreshToken,
                RefreshTokenExpiration = DateTime.UtcNow.AddDays(7),
                User = _mapper.Map<GetUser>(newUser),
                IsVendor = roles.Contains("Vendor"),
                Roles = roles.ToList()
            });
        }

    }
}