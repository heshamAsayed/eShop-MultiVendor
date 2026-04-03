using AutoMapper;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation
{
    public class ProductService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
    {
        //Create Product
        public async Task<ServiceResponse<GetProduct>> CreateProduct(CreateProduct product)
        {
            var entityMap = _mapper.Map<Product>(product);
            await _unitOfWork.Products.AddAsync(entityMap);
            var result = await _unitOfWork.CommitChangeAsync();
            if (result > 0)
                return ServiceResponse<GetProduct>.Success(_mapper.Map<GetProduct>(entityMap), "Product Created Successful");

            return ServiceResponse<GetProduct>.Failure("Product Can't Created");
        }

        //Delete Product 
        public async Task<ServiceResponse<GetProduct>> DeleteProduct(string id)
        {
            var product = await _unitOfWork.Products.GetByIDAsync(id);
            if (product == null)
                return ServiceResponse<GetProduct>.Failure("The Product Not Found");

            _unitOfWork.Products.DeleteAsync(product);
            await _unitOfWork.CommitChangeAsync();
            return ServiceResponse<GetProduct>.Success(_mapper.Map<GetProduct>(product), "Product Deleted Successful");
        }

        //Retriver one
        public async Task<ServiceResponse<GetProduct>?> GetProductById(string id)
        {
            var product = await _unitOfWork.Products.GetByIDAsync(id);
            if (product == null)
                return null;
            var entityMap = _mapper.Map<GetProduct>(product);
            return ServiceResponse<GetProduct>.Success(entityMap);
        }
        //Retriver All
        public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsAsync()
        {
            var Products = await _unitOfWork.Products.GetAllAsync();
            return ServiceResponse<IEnumerable<GetProduct>>.Success(
                _mapper.Map<IEnumerable<GetProduct>>(Products),
                "Reterival All Products Succesfully");
        }

        //Update Product 
        public async Task<ServiceResponse<GetProduct>> UpdateProduct(UpdateProduct product)
        {
            var existingProduct = await _unitOfWork.Products.GetByIDAsync(product.Id);

            if (existingProduct == null)
                return ServiceResponse<GetProduct>.Failure("The Product Not Found");

            _mapper.Map(product, existingProduct);
            _unitOfWork.Products.UpdateAsync(existingProduct);
            await _unitOfWork.CommitChangeAsync();

            return ServiceResponse<GetProduct>.Success(
                _mapper.Map<GetProduct>(existingProduct),
                "Product Updated");
        }

        public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByNameAsync(string name)
        {
            return ServiceResponse<IEnumerable<GetProduct>>.Success(
                _mapper.Map<IEnumerable<GetProduct>>(await _unitOfWork.Products.GetAllByNameAsync(name)),
                "Reterival All Products Succesfully");
        }

        public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByCategoryNameAsync(string categoryName)
        {
            var products = await _unitOfWork.Products.GetAllWithIncludesAsync(p => p.Category);
            var filtered = products.Where(p => p.Category.Name == categoryName);
            if (!filtered.Any())
                return ServiceResponse<IEnumerable<GetProduct>>.Failure("No products found in this category");

            return ServiceResponse<IEnumerable<GetProduct>>.Success(
                _mapper.Map<IEnumerable<GetProduct>>(products),
                "Products retrieved successfully");
        }


    }
}
