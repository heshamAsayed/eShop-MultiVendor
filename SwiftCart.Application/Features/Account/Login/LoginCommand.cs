using MediatR;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Response;
using SwiftCart.Application.DTOs.Response;


namespace SwiftCart.Application.Features.Account.Login
{
    public record LoginCommand(LoginUserDto model) : IRequest<ServiceResponse<AuthResponse>>;
}
