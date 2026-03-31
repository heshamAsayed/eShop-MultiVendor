using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces
{
    public interface IProductService
    {
        Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsAsync();
        Task<ServiceResponse<GetProduct>> GetProductById(Guid id);
        Task<ServiceResponse<GetProduct>> CreateProduct(CreateProduct product);
        Task<ServiceResponse<GetProduct>> UpdateProduct(UpdateProduct product);
        Task<ServiceResponse<GetProduct>> DeleteProduct(Guid id);
        Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByCategoryNameAsync(string categoryName);
    }


}
