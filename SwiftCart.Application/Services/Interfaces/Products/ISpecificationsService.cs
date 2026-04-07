using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces.Products
{
    public interface ISpecificationsService
    {
        Task<ServiceResponse<GetSpecificationsDto>> CreateSpecificationAsync(CreateSpecificationsDto specDto);
        Task<ServiceResponse<GetSpecificationsDto>> GetSpecificationByIdAsync(string id);
        Task<ServiceResponse<IEnumerable<GetSpecificationsDto>>> GetProductSpecificationsAsync(string productItemId);
        Task<ServiceResponse<IEnumerable<GetSpecificationsDto>>> GetAllSpecificationsAsync();
        Task<ServiceResponse<GetSpecificationsDto>> UpdateSpecificationAsync(string specId, UpdateSpecificationsDto specDto);
        Task<ServiceResponse<bool>> DeleteSpecificationAsync(string specId);
    }
}
