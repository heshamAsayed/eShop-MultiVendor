using AutoMapper;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Products;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.Products
{
    public class ProductItemService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductItemService
    {
        public async Task<ServiceResponse<GetProductItemDto>> CreateProductItemAsync(CreateProductItemDto itemDto)
        {
            try
            {
                var product = await _unitOfWork.Products.GetByIDAsync(itemDto.ProductId);
                if (product == null)
                    return ServiceResponse<GetProductItemDto>.Failure("Product not found");

                var productItem = new ProductItem(product, itemDto.Color, itemDto.Size);

                await _unitOfWork.ProductItems.AddAsync(productItem);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<GetProductItemDto>.Success(_mapper.Map<GetProductItemDto>(productItem), "Product item created successfully");

                return ServiceResponse<GetProductItemDto>.Failure("Failed to create product item");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetProductItemDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetProductItemDto>> GetProductItemByIdAsync(string id)
        {
            try
            {
                var items = await _unitOfWork.ProductItems.GetAllWithIncludesAsync(i => i.Product, i => i.Images, i => i.Specifications);
                var item = items?.FirstOrDefault(i => i.Id == id);
                if (item == null)
                    return ServiceResponse<GetProductItemDto>.Failure("Product item not found");

                return ServiceResponse<GetProductItemDto>.Success(_mapper.Map<GetProductItemDto>(item));
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetProductItemDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetProductItemDto>>> GetProductItemsByProductIdAsync(string productId)
        {
            try
            {
                var items = await _unitOfWork.ProductItems.GetAllWithIncludesAsync(i => i.Product, i => i.Images);
                var productItems = items?
                    .Where(i => i.Product.Id == productId)
                    .ToList() ?? new List<ProductItem>();

                if (!productItems.Any())
                    return ServiceResponse<IEnumerable<GetProductItemDto>>.Success(new List<GetProductItemDto>(), "No items found");

                return ServiceResponse<IEnumerable<GetProductItemDto>>.Success(
                    _mapper.Map<IEnumerable<GetProductItemDto>>(productItems),
                    "Product items retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetProductItemDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetProductItemDto>>> GetAllProductItemsAsync()
        {
            try
            {
                var items = await _unitOfWork.ProductItems.GetAllWithIncludesAsync(i => i.Product, i => i.Images);
                if (items == null || !items.Any())
                    return ServiceResponse<IEnumerable<GetProductItemDto>>.Success(new List<GetProductItemDto>(), "No items found");

                return ServiceResponse<IEnumerable<GetProductItemDto>>.Success(
                    _mapper.Map<IEnumerable<GetProductItemDto>>(items),
                    "All product items retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetProductItemDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetProductItemDto>> UpdateProductItemAsync(string itemId, UpdateProductItemDto itemDto)
        {
            try
            {
                var items = await _unitOfWork.ProductItems.GetAllWithIncludesAsync(i => i.Product);
                var item = items?.FirstOrDefault(i => i.Id == itemId);
                if (item == null)
                    return ServiceResponse<GetProductItemDto>.Failure("Product item not found");

                item.Color = itemDto.Color ?? item.Color;
                item.Size = itemDto.Size ?? item.Size;

                _unitOfWork.ProductItems.UpdateAsync(item);
                await _unitOfWork.CommitChangeAsync();

                return ServiceResponse<GetProductItemDto>.Success(_mapper.Map<GetProductItemDto>(item), "Product item updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetProductItemDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteProductItemAsync(string itemId)
        {
            try
            {
                var item = await _unitOfWork.ProductItems.GetByIDAsync(itemId);
                if (item == null)
                    return ServiceResponse<bool>.Failure("Product item not found");

                await _unitOfWork.ProductItems.DeleteByIdAsync(itemId);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Product item deleted successfully")
                    : ServiceResponse<bool>.Failure("Failed to delete product item");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
