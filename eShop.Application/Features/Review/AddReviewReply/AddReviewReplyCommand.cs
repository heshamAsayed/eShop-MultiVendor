using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Review.AddReviewReply
{
    public record AddReviewReplyCommand(string ReviewId, string UserId, CreateReviewReplyDto ReplyDto)
        : IRequest<ServiceResponse<GetReviewReplyDto>>;
}
