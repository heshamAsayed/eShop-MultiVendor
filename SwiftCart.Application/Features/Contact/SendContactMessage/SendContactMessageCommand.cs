using MediatR;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Contact.SendContactMessage
{
    public record SendContactMessageCommand(
        string FirstName,
        string LastName,
        string Email,
        string Subject,
        string Message) : IRequest<ServiceResponse<bool>>;
}
