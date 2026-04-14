using MediatR;
using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Identity.Response;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Account.Register
{
    public record RegisterCommand(RegisterDto model) : IRequest<ServiceResponse<AuthResponse>>;
}
