using MediatR;
using Microsoft.Extensions.Logging;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Contact.SendContactMessage
{
    public class SendContactMessageHandler(ILogger<SendContactMessageHandler> logger)
        : IRequestHandler<SendContactMessageCommand, ServiceResponse<bool>>
    {
        public Task<ServiceResponse<bool>> Handle(SendContactMessageCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Contact message received from {Email}: {Subject}", request.Email, request.Subject);
            return Task.FromResult(ServiceResponse<bool>.Success(
                true,
                "Thank you for your message! We'll get back to you within 24 hours."));
        }
    }
}
