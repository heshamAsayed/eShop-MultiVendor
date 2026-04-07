using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces.Reviews
{
    public interface IReviewService
    {
        Task<ServiceResponse<GetReviewDto>> CreateReviewAsync(string userId, CreateReviewDto reviewDto);
        Task<ServiceResponse<GetReviewDto>> GetReviewByIdAsync(string id);
        Task<ServiceResponse<IEnumerable<GetReviewDto>>> GetProductReviewsAsync(string productId);
        Task<ServiceResponse<IEnumerable<GetReviewDto>>> GetUserReviewsAsync(string userId);
        Task<ServiceResponse<IEnumerable<GetReviewDto>>> GetAllReviewsAsync();
        Task<ServiceResponse<GetReviewDto>> UpdateReviewAsync(string reviewId, UpdateReviewDto reviewDto);
        Task<ServiceResponse<bool>> DeleteReviewAsync(string reviewId);
        Task<ServiceResponse<GetReviewReplyDto>> AddReplyToReviewAsync(string reviewId, string userId, CreateReviewReplyDto replyDto);
        Task<ServiceResponse<bool>> DeleteReviewReplyAsync(string replyId);
    }
}
