using MediatR;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Response;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Account.Register
{
    public record RegisterCommand(RegisterDto model) : IRequest<ServiceResponse<AuthResponse>>;
}
