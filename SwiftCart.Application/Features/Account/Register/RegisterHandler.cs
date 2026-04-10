using MediatR;
using SwiftCart.Application.DTOs.Identity.Response;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;

namespace SwiftCart.Application.Features.Account.Register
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
