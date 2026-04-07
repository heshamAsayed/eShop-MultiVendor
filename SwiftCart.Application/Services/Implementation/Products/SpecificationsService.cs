using AutoMapper;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Products;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.Products
{
    public class SpecificationsService(IUnitOfWork _unitOfWork, IMapper _mapper) : ISpecificationsService
    {
        public async Task<ServiceResponse<GetSpecificationsDto>> CreateSpecificationAsync(CreateSpecificationsDto specDto)
        {
            try
            {
                var productItem = await _unitOfWork.ProductItems.GetByIDAsync(specDto.ProductItemId);
                if (productItem == null)
                    return ServiceResponse<GetSpecificationsDto>.Failure("Product item not found");

                var spec = new Specifications(productItem, specDto.SpecKey, specDto.SpecValue);

                await _unitOfWork.Specifications.AddAsync(spec);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<GetSpecificationsDto>.Success(_mapper.Map<GetSpecificationsDto>(spec), "Specification created successfully");

                return ServiceResponse<GetSpecificationsDto>.Failure("Failed to create specification");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetSpecificationsDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetSpecificationsDto>> GetSpecificationByIdAsync(string id)
        {
            try
            {
                var specs = await _unitOfWork.Specifications.GetAllWithIncludesAsync(s => s.ProductItem);
                var spec = specs?.FirstOrDefault(s => s.Id == id);
                if (spec == null)
                    return ServiceResponse<GetSpecificationsDto>.Failure("Specification not found");

                return ServiceResponse<GetSpecificationsDto>.Success(_mapper.Map<GetSpecificationsDto>(spec));
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetSpecificationsDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetSpecificationsDto>>> GetProductSpecificationsAsync(string productItemId)
        {
            try
            {
                var specs = await _unitOfWork.Specifications.GetAllWithIncludesAsync(s => s.ProductItem);
                var productSpecs = specs?
                    .Where(s => s.ProductItem.Id == productItemId)
                    .ToList() ?? new List<Specifications>();

                if (!productSpecs.Any())
                    return ServiceResponse<IEnumerable<GetSpecificationsDto>>.Success(new List<GetSpecificationsDto>(), "No specifications found");

                return ServiceResponse<IEnumerable<GetSpecificationsDto>>.Success(
                    _mapper.Map<IEnumerable<GetSpecificationsDto>>(productSpecs),
                    "Specifications retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetSpecificationsDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetSpecificationsDto>>> GetAllSpecificationsAsync()
        {
            try
            {
                var specs = await _unitOfWork.Specifications.GetAllWithIncludesAsync(s => s.ProductItem);
                if (specs == null || !specs.Any())
                    return ServiceResponse<IEnumerable<GetSpecificationsDto>>.Success(new List<GetSpecificationsDto>(), "No specifications found");

                return ServiceResponse<IEnumerable<GetSpecificationsDto>>.Success(
                    _mapper.Map<IEnumerable<GetSpecificationsDto>>(specs),
                    "All specifications retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetSpecificationsDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetSpecificationsDto>> UpdateSpecificationAsync(string specId, UpdateSpecificationsDto specDto)
        {
            try
            {
                var specs = await _unitOfWork.Specifications.GetAllWithIncludesAsync(s => s.ProductItem);
                var spec = specs?.FirstOrDefault(s => s.Id == specId);
                if (spec == null)
                    return ServiceResponse<GetSpecificationsDto>.Failure("Specification not found");

                spec.SpecKey = specDto.SpecKey ?? spec.SpecKey;
                spec.SpecValue = specDto.SpecValue ?? spec.SpecValue;

                _unitOfWork.Specifications.UpdateAsync(spec);
                await _unitOfWork.CommitChangeAsync();

                return ServiceResponse<GetSpecificationsDto>.Success(_mapper.Map<GetSpecificationsDto>(spec), "Specification updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetSpecificationsDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteSpecificationAsync(string specId)
        {
            try
            {
                var spec = await _unitOfWork.Specifications.GetByIDAsync(specId);
                if (spec == null)
                    return ServiceResponse<bool>.Failure("Specification not found");

                await _unitOfWork.Specifications.DeleteByIdAsync(specId);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Specification deleted successfully")
                    : ServiceResponse<bool>.Failure("Failed to delete specification");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
