using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.Vendor;

namespace eShop.Application.Services.Interfaces
{
    public interface IProductService
    {
        Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsAsync();
        Task<ServiceResponse<GetProduct>> GetProductById(string id);
        Task<ServiceResponse<GetProduct>> CreateProduct(CreateProduct product);
        Task<ServiceResponse<GetProduct>> UpdateProduct(UpdateProduct product);
        Task<ServiceResponse<GetProduct>> DeleteProduct(string id);
        Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByCategoryNameAsync(string categoryName);
        Task<ServiceResponse<IEnumerable<VendorProductRowDto>>> GetVendorProductsAsync(string vendorUserId);
        Task<ServiceResponse<bool>> SoftDeleteProductAsync(string productId, string vendorUserId);
    }


}
