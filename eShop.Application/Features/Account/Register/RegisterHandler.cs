using MediatR;
using eShop.Application.DTOs.Identity.Response;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces.Auth;

namespace eShop.Application.Features.Account.Register
{
    public class RegisterHandler(IAuthService _authService) : IRequestHandler<RegisterCommand, ServiceResponse<AuthResponse>>
    {
        public async Task<ServiceResponse<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var result = await _authService.RegisterAsync(request.model);
            return result;
        }
    }
}
