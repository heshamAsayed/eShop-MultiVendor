using SwiftCart.Application.DTOs.Offers;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces.Offers
{
    public interface IOfferService
    {
        Task<ServiceResponse<GetOfferDto>> CreateOfferAsync(CreateOfferDto offerDto);
        Task<ServiceResponse<GetOfferDto>> GetOfferByIdAsync(string id);
        Task<ServiceResponse<IEnumerable<GetOfferDto>>> GetProductOffersAsync(string productId);
        Task<ServiceResponse<IEnumerable<GetOfferDto>>> GetActiveOffersAsync();
        Task<ServiceResponse<IEnumerable<GetOfferDto>>> GetAllOffersAsync();
        Task<ServiceResponse<GetOfferDto>> UpdateOfferAsync(string offerId, UpdateOfferDto offerDto);
        Task<ServiceResponse<bool>> DeleteOfferAsync(string offerId);
    }
}
