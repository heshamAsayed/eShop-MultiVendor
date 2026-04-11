using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Review.AddReviewReply
{
    public record AddReviewReplyCommand(string ReviewId, string UserId, CreateReviewReplyDto ReplyDto)
        : IRequest<ServiceResponse<GetReviewReplyDto>>;
}
