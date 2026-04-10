using MediatR;
using Microsoft.AspNetCore.Identity;
using SwiftCart.Application.DTOs.Identity.Response;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Core.Entities.Identity;


namespace SwiftCart.Application.Features.Account.Login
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
