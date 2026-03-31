using AutoMapper;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation
{
    public class CategorySerivce(IUnitOfWork _unitOfWork, IMapper _mapper) : ICategoryService
    {
        //Create Category
        public async Task<ServiceResponse<GetCategory>> CreateCategory(CreateCategory category)
        {
            var entityMap = _mapper.Map<Category>(category);
            await _unitOfWork.Categories.AddAsync(entityMap);
            var result = await _unitOfWork.CommitChangeAsync();
            if (result > 0)
                return new ServiceResponse<GetCategory> { Message = "Category Created Successful" };

            return new ServiceResponse<GetCategory>
            {
                IsSuccess = false,
                Message = "Category Can't Created ",
                Data = _mapper.Map<GetCategory>(entityMap)
            };
        }

        //Delete Category 
        public async Task<ServiceResponse<GetCategory>> DeleteCategory(Guid id)
        {
            var category = await _unitOfWork.Categories.GetByIDAsync(id);
            if (category == null)
                return new ServiceResponse<GetCategory> { IsSuccess = false, Message = "The Category Not Found" };

            _unitOfWork.Categories.DeleteAsync(category);
            await _unitOfWork.CommitChangeAsync();
            return new ServiceResponse<GetCategory> { Message = "Category Deleted Successful", Data = _mapper.Map<GetCategory>(category) };

        }

        //Retriver one
        public async Task<ServiceResponse<GetCategory>?> GetCategoryById(Guid id)
        {
            var category = await _unitOfWork.Categories.GetByIDAsync(id);
            if (category == null)
                return null;
            var entityMap = _mapper.Map<GetCategory>(category);
            return new ServiceResponse<GetCategory>
            {
                Data = entityMap
            };
        }
        //Retriver one

        public async Task<ServiceResponse<IEnumerable<GetCategory>>> GetCategoriesAsync()
        {
            var Categories = await _unitOfWork.Categories.GetAllAsync();
            return new ServiceResponse<IEnumerable<GetCategory>>
            {
                Message = "Reterival All Categories Succesfully",
                Data = _mapper.Map<IEnumerable<GetCategory>>(Categories)
            };
        }
        //Update Category 
        public async Task<ServiceResponse<GetCategory>> UpdateCategory(UpdateCategory category)
        {
            var entityMap = _mapper.Map<Category>(category);
            _unitOfWork.Categories.UpdateAsync(entityMap);
            await _unitOfWork.CommitChangeAsync();

            return new ServiceResponse<GetCategory>
            {
                Message = "Category Updated",
                Data = _mapper.Map<GetCategory>(entityMap)
            };
        }

        public async Task<ServiceResponse<GetCategory>> GetCategoryByNameAsync(string name)
        {
            var category = await _unitOfWork.Categories.GetFirstOrDefaultByNameAsync(name);
            if (category == null)
                return new ServiceResponse<GetCategory>
                { IsSuccess = false, Message = "The Category Not Found", Data = null };
            return new ServiceResponse<GetCategory>
            {
                Message = "Reterival Category Succesfully",
                Data = _mapper.Map<GetCategory>(category)
            };
        }
    }
}
