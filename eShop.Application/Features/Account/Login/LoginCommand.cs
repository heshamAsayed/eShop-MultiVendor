using MediatR;
using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Identity.Response;
using eShop.Application.DTOs.Response;


namespace eShop.Application.Features.Account.Login
{
    public record LoginCommand(LoginUserDto model) : IRequest<ServiceResponse<AuthResponse>>;
}
