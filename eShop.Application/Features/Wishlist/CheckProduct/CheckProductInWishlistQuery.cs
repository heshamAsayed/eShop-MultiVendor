using MediatR;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Wishlist.CheckProduct
{
    /// <summary>
    /// Query ?????? ?? ???? ???? ?? ???????
    /// </summary>
    public class CheckProductInWishlistQuery : IRequest<ServiceResponse<bool>>
    {
        public string UserId { get; set; }
        public string ProductId { get; set; }

        public CheckProductInWishlistQuery(string userId, string productId)
        {
            UserId = userId;
            ProductId = productId;
        }
    }
}
