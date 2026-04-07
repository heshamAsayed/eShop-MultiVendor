using AutoMapper;
using SwiftCart.Application.DTOs.Offers;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Offers;
using SwiftCart.Core.Entities.SubscribeOffers;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.Offers
{
    public class OfferService(IUnitOfWork _unitOfWork, IMapper _mapper) : IOfferService
    {
        public async Task<ServiceResponse<GetOfferDto>> CreateOfferAsync(CreateOfferDto offerDto)
        {
            try
            {
                var product = await _unitOfWork.Products.GetByIDAsync(offerDto.ProductId);
                if (product == null)
                    return ServiceResponse<GetOfferDto>.Failure("Product not found");

                var offer = new Offer
                {
                    Title = offerDto.Title,
                    Description = offerDto.Description,
                    DiscountPercentage = offerDto.DiscountPercentage,
                    Product = product,
                    ValidUntil = offerDto.ValidUntil,
                    MaxUses = offerDto.MaxUses,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Offers.AddAsync(offer);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<GetOfferDto>.Success(_mapper.Map<GetOfferDto>(offer), "Offer created successfully");

                return ServiceResponse<GetOfferDto>.Failure("Failed to create offer");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetOfferDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetOfferDto>> GetOfferByIdAsync(string id)
        {
            try
            {
                var offers = await _unitOfWork.Offers.GetAllWithIncludesAsync(o => o.Product);
                var offer = offers?.FirstOrDefault(o => o.Id == id);
                if (offer == null)
                    return ServiceResponse<GetOfferDto>.Failure("Offer not found");

                return ServiceResponse<GetOfferDto>.Success(_mapper.Map<GetOfferDto>(offer));
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetOfferDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetOfferDto>>> GetProductOffersAsync(string productId)
        {
            try
            {
                var offers = await _unitOfWork.Offers.GetAllWithIncludesAsync(o => o.Product);
                var productOffers = offers?
                    .Where(o => o.Product.Id == productId)
                    .ToList() ?? new List<Offer>();

                if (!productOffers.Any())
                    return ServiceResponse<IEnumerable<GetOfferDto>>.Success(new List<GetOfferDto>(), "No offers found");

                return ServiceResponse<IEnumerable<GetOfferDto>>.Success(
                    _mapper.Map<IEnumerable<GetOfferDto>>(productOffers),
                    "Offers retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetOfferDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetOfferDto>>> GetActiveOffersAsync()
        {
            try
            {
                var allOffers = await _unitOfWork.Offers.GetAllWithIncludesAsync(o => o.Product);
                var activeOffers = allOffers?
                    .Where(o => o.ValidUntil == null || o.ValidUntil > DateTime.UtcNow)
                    .ToList() ?? new List<Offer>();

                if (!activeOffers.Any())
                    return ServiceResponse<IEnumerable<GetOfferDto>>.Success(new List<GetOfferDto>(), "No active offers found");

                return ServiceResponse<IEnumerable<GetOfferDto>>.Success(
                    _mapper.Map<IEnumerable<GetOfferDto>>(activeOffers),
                    "Active offers retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetOfferDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetOfferDto>>> GetAllOffersAsync()
        {
            try
            {
                var offers = await _unitOfWork.Offers.GetAllWithIncludesAsync(o => o.Product);
                if (offers == null || !offers.Any())
                    return ServiceResponse<IEnumerable<GetOfferDto>>.Success(new List<GetOfferDto>(), "No offers found");

                return ServiceResponse<IEnumerable<GetOfferDto>>.Success(
                    _mapper.Map<IEnumerable<GetOfferDto>>(offers),
                    "All offers retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetOfferDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetOfferDto>> UpdateOfferAsync(string offerId, UpdateOfferDto offerDto)
        {
            try
            {
                var offers = await _unitOfWork.Offers.GetAllWithIncludesAsync(o => o.Product);
                var offer = offers?.FirstOrDefault(o => o.Id == offerId);
                if (offer == null)
                    return ServiceResponse<GetOfferDto>.Failure("Offer not found");

                offer.Title = offerDto.Title ?? offer.Title;
                offer.Description = offerDto.Description ?? offer.Description;
                offer.DiscountPercentage = offerDto.DiscountPercentage ?? offer.DiscountPercentage;
                offer.ValidUntil = offerDto.ValidUntil;
                offer.MaxUses = offerDto.MaxUses;

                _unitOfWork.Offers.UpdateAsync(offer);
                await _unitOfWork.CommitChangeAsync();

                return ServiceResponse<GetOfferDto>.Success(_mapper.Map<GetOfferDto>(offer), "Offer updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetOfferDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteOfferAsync(string offerId)
        {
            try
            {
                var offer = await _unitOfWork.Offers.GetByIDAsync(offerId);
                if (offer == null)
                    return ServiceResponse<bool>.Failure("Offer not found");

                await _unitOfWork.Offers.DeleteByIdAsync(offerId);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Offer deleted successfully")
                    : ServiceResponse<bool>.Failure("Failed to delete offer");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
