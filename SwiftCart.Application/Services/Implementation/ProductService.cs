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
                return new ServiceResponse<GetProduct> { Message = "Product Created Successful" };

            return new ServiceResponse<GetProduct>
            {
                IsSuccess = false,
                Message = "Product Can't Created ",
                Data = _mapper.Map<GetProduct>(entityMap)
            };
        }

        //Delete Product 
        public async Task<ServiceResponse<GetProduct>> DeleteProduct(Guid id)
        {
            var product = await _unitOfWork.Products.GetByIDAsync(id);
            if (product == null)
                return new ServiceResponse<GetProduct> { IsSuccess = false, Message = "The Product Not Found" };

            _unitOfWork.Products.DeleteAsync(product);
            await _unitOfWork.CommitChangeAsync();
            return new ServiceResponse<GetProduct> { Message = "Product Deleted Successful", Data = _mapper.Map<GetProduct>(product) };

        }

        //Retriver one
        public async Task<ServiceResponse<GetProduct>?> GetProductById(Guid id)
        {
            var product = await _unitOfWork.Products.GetByIDAsync(id);
            if (product == null)
                return null;
            var entityMap = _mapper.Map<GetProduct>(product);
            return new ServiceResponse<GetProduct>
            {
                Data = entityMap
            };
        }
        //Retriver one

        public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsAsync()
        {
            var Products = await _unitOfWork.Products.GetAllAsync();
            return new ServiceResponse<IEnumerable<GetProduct>>
            {
                Message = "Reterival All Products Succesfully",
                Data = _mapper.Map<IEnumerable<GetProduct>>(Products)
            };
        }

        //Update Product 
        public async Task<ServiceResponse<GetProduct>> UpdateProduct(UpdateProduct product)
        {
            var entityMap = _mapper.Map<Product>(product);
            _unitOfWork.Products.UpdateAsync(entityMap);
            await _unitOfWork.CommitChangeAsync();

            return new ServiceResponse<GetProduct>
            {
                Message = "Product Updated",
                Data = _mapper.Map<GetProduct>(entityMap)
            };
        }

        public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByNameAsync(string name)
        {
            return new ServiceResponse<IEnumerable<GetProduct>>
            {
                Message = "Reterival All Products Succesfully",
                Data = _mapper.Map<IEnumerable<GetProduct>>(await _unitOfWork.Products.GetAllByNameAsync(name))
            };
        }

        public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByCategoryNameAsync(string categoryName)
        {
            var products = await _unitOfWork.Products.GetAllPrpertyByValueAsync("CategoryName", categoryName);
            return new ServiceResponse<IEnumerable<GetProduct>>
            {
                Message = "Reterival All Products Succesfully",
                Data = _mapper.Map<IEnumerable<GetProduct>>(products)
            };
        }
    }
}
