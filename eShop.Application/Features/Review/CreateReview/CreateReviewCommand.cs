using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Review.CreateReview
{
    public record CreateReviewCommand(string UserId, CreateReviewDto ReviewDto) : IRequest<ServiceResponse<GetReviewDto>>;
}
