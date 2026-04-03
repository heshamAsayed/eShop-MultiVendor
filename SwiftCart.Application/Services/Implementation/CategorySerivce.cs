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
        #region Admin Only
        //Create Category
        public async Task<ServiceResponse<GetCategory>> CreateCategory(CreateCategory category)
        {
            var entityMap = _mapper.Map<Category>(category);
            await _unitOfWork.Categories.AddAsync(entityMap);
            var result = await _unitOfWork.CommitChangeAsync();
            if (result > 0)
                return ServiceResponse<GetCategory>.Success(_mapper.Map<GetCategory>(entityMap), "Category Created Successful");

            return ServiceResponse<GetCategory>.Failure("Category Can't Created");
        }

        //Delete Category 
        public async Task<ServiceResponse<GetCategory>> DeleteCategory(string id)
        {
            var category = await _unitOfWork.Categories.GetByIDAsync(id);
            if (category == null)
                return ServiceResponse<GetCategory>.Failure("The Category Not Found");

            _unitOfWork.Categories.DeleteAsync(category);
            await _unitOfWork.CommitChangeAsync();
            return ServiceResponse<GetCategory>.Success(_mapper.Map<GetCategory>(category), "Category Deleted Successful");
        }


        //Update Category 
        public async Task<ServiceResponse<GetCategory>> UpdateCategory(UpdateCategory category)
        {
            var existingCategory = await _unitOfWork.Categories.GetByIDAsync(category.Id);
            if (existingCategory == null)
                return ServiceResponse<GetCategory>.Failure("Not Found");

            _mapper.Map(category, existingCategory);
            _unitOfWork.Categories.UpdateAsync(existingCategory);
            await _unitOfWork.CommitChangeAsync();

            return ServiceResponse<GetCategory>.Success(
                _mapper.Map<GetCategory>(existingCategory),
                "Category Updated");
        }

        #endregion

        //Retriver one
        public async Task<ServiceResponse<GetCategory>?> GetCategoryById(string id)
        {
            var category = await _unitOfWork.Categories.GetByIDAsync(id);
            if (category == null)
                return null;
            var entityMap = _mapper.Map<GetCategory>(category);
            return ServiceResponse<GetCategory>.Success(entityMap);
        }
        //Retriver all

        public async Task<ServiceResponse<IEnumerable<GetCategory>>> GetCategoriesAsync()
        {
            var Categories = await _unitOfWork.Categories.GetAllAsync();
            return ServiceResponse<IEnumerable<GetCategory>>.Success(
                _mapper.Map<IEnumerable<GetCategory>>(Categories),
                "Reterival All Categories Succesfully");
        }

        public async Task<ServiceResponse<GetCategory>> GetCategoryByNameAsync(string name)
        {
            var category = await _unitOfWork.Categories.GetFirstOrDefaultByNameAsync(name);
            if (category == null)
                return ServiceResponse<GetCategory>.Failure("The Category Not Found");
            return ServiceResponse<GetCategory>.Success(
                _mapper.Map<GetCategory>(category),
                "Reterival Category Succesfully");
        }
    }
}
