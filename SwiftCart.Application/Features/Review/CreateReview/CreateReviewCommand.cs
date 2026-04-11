using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Review.CreateReview
{
    public record CreateReviewCommand(string UserId, CreateReviewDto ReviewDto) : IRequest<ServiceResponse<GetReviewDto>>;
}
