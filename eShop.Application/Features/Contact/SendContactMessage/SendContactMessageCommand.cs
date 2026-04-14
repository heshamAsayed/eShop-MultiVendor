using MediatR;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Contact.SendContactMessage
{
    public record SendContactMessageCommand(
        string FirstName,
        string LastName,
        string Email,
        string Subject,
        string Message) : IRequest<ServiceResponse<bool>>;
}
