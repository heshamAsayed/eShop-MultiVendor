using MediatR;
using Microsoft.AspNetCore.Identity;
using eShop.Application.DTOs.Identity.Response;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces.Auth;
using eShop.Core.Entities.Identity;


namespace eShop.Application.Features.Account.Login
{
    public class LoginHandler(
        IAuthService _authService,
        UserManager<ApplicationUser> userManager
        ) : IRequestHandler<LoginCommand, ServiceResponse<AuthResponse>>
    {

        public async Task<ServiceResponse<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            //var res = await _authService.LoginAsync(request.model);
            var result = await _authService.LoginAsync(request.model);
            return result;

        }
    }
}
