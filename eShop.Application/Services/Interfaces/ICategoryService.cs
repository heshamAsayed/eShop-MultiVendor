using eShop.Application.DTOs.Category;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ServiceResponse<IEnumerable<GetCategory>>> GetCategoriesAsync();
        Task<ServiceResponse<GetCategory>> GetCategoryById(string id);
        Task<ServiceResponse<GetCategory>> GetCategoryByNameAsync(string name);

        // Admin
        Task<ServiceResponse<GetCategory>> CreateCategory(CreateCategory product);
        Task<ServiceResponse<GetCategory>> UpdateCategory(UpdateCategory product);
        Task<ServiceResponse<GetCategory>> DeleteCategory(string id);
    }


}
