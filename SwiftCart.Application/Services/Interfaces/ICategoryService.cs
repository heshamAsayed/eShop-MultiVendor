using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ServiceResponse<IEnumerable<GetCategory>>> GetCategoriesAsync();
        Task<ServiceResponse<GetCategory>> GetCategoryById(Guid id);
        Task<ServiceResponse<GetCategory>> GetCategoryByNameAsync(string name);
        Task<ServiceResponse<GetCategory>> CreateCategory(CreateCategory product);
        Task<ServiceResponse<GetCategory>> UpdateCategory(UpdateCategory product);
        Task<ServiceResponse<GetCategory>> DeleteCategory(Guid id);
    }


}
