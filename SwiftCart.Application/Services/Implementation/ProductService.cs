using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.Vendor;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Interfaces;
using System.Linq;

namespace SwiftCart.Application.Services.Implementation
{
    public class ProductService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
    {
        private async Task<VendorProfile?> ResolveVendorByUserIdAsync(string vendorUserId)
        {
            var vendors = await _unitOfWork.VendorProfiles.GetAllWithIncludesAsync(v => v.User);
            return vendors?.FirstOrDefault(v => v.User.Id == vendorUserId);
        }

        public async Task<ServiceResponse<GetProduct>> CreateProduct(CreateProduct product)
        {
            if (string.IsNullOrWhiteSpace(product.SellerId))
                return ServiceResponse<GetProduct>.Failure("Seller is required");

            var vendor = await _unitOfWork.VendorProfiles.GetByIDAsync(product.SellerId)
                ?? await ResolveVendorByUserIdAsync(product.SellerId);
            if (vendor == null)
                return ServiceResponse<GetProduct>.Failure("Vendor not found");

            var category = await _unitOfWork.Categories.GetByIDAsync(product.CategoryId);
            if (category == null)
                return ServiceResponse<GetProduct>.Failure("Category not found");

            if (string.IsNullOrWhiteSpace(product.ThumbnailUrl))
                return ServiceResponse<GetProduct>.Failure("Thumbnail is required");

            var entityMap = _mapper.Map<Product>(product);
            entityMap.Vendor = vendor;
            entityMap.Category = category;
            entityMap.Thumbnail = new Resources(product.ThumbnailUrl, true);

            await _unitOfWork.Products.AddAsync(entityMap);
            var result = await _unitOfWork.CommitChangeAsync();
            if (result > 0)
                return ServiceResponse<GetProduct>.Success(_mapper.Map<GetProduct>(entityMap), "Product Created Successful");

            return ServiceResponse<GetProduct>.Failure("Product Can't Created");
        }

        public async Task<ServiceResponse<GetProduct>> DeleteProduct(string id)
        {
            var product = await _unitOfWork.Products.GetByIDAsync(id);
            if (product == null)
                return ServiceResponse<GetProduct>.Failure("The Product Not Found");

            await _unitOfWork.Products.DeleteByIdAsync(id);
            var result = await _unitOfWork.CommitChangeAsync();
            return result > 0 ? ServiceResponse<GetProduct>.Success(_mapper.Map<GetProduct>(product), "Product Deleted Successful") :
               ServiceResponse<GetProduct>.Failure("Product Can't Deleted");
        }

        public async Task<ServiceResponse<GetProduct>?> GetProductById(string id)
        {
            var batch = await _unitOfWork.Products.GetAllWithQueryAsync(q =>
            {
                IQueryable<Product> x = q
                    .Include(p => p.Thumbnail)
                    .Include(p => p.Category)
                    .Include(p => p.Vendor)
                        .ThenInclude(v => v.User)
                    .Include(p => p.ProductItems)
                        .ThenInclude(pi => pi.Images)
                    .Include(p => p.ProductItems)
                        .ThenInclude(pi => pi.Specifications)
                    .Include(p => p.Reviews)
                        .ThenInclude(r => r.User)
                    .Include(p => p.Reviews)
                        .ThenInclude(r => r.Replies)
                            .ThenInclude(reply => reply.User)
                    .Include(p => p.Reviews)
                        .ThenInclude(r => r.Replies)
                            .ThenInclude(reply => reply.Replies)
                                .ThenInclude(sub => sub.User)
                    .Where(p => p.Id == id);
                return x;
            });
            var product = batch?.FirstOrDefault();
            if (product == null)
                return null;
            var entityMap = _mapper.Map<GetProduct>(product);
            return ServiceResponse<GetProduct>.Success(entityMap);
        }

        public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsAsync()
        {
            var Products = await _unitOfWork.Products.GetAllWithQueryAsync(q =>
                q.Include(p => p.Thumbnail)
                    .Include(p => p.Category)
                    .Include(p => p.Vendor)
                        .ThenInclude(v => v.User)
                    .Include(p => p.Reviews));
            return ServiceResponse<IEnumerable<GetProduct>>.Success(
                _mapper.Map<IEnumerable<GetProduct>>(Products),
                "Reterival All Products Succesfully");
        }

        public async Task<ServiceResponse<GetProduct>> UpdateProduct(UpdateProduct product)
        {
            var existingProduct = await _unitOfWork.Products.GetByIDAsync(product.Id);

            if (existingProduct == null)
                return ServiceResponse<GetProduct>.Failure("The Product Not Found");

            var category = await _unitOfWork.Categories.GetByIDAsync(product.CategoryId);
            if (category == null)
                return ServiceResponse<GetProduct>.Failure("Category not found");

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.Brand = product.Brand;
            existingProduct.Category = category;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(product.ThumbnailUrl))
                existingProduct.Thumbnail = new Resources(product.ThumbnailUrl, true);

            _unitOfWork.Products.UpdateAsync(existingProduct);
            await _unitOfWork.CommitChangeAsync();

            return ServiceResponse<GetProduct>.Success(
                _mapper.Map<GetProduct>(existingProduct),
                "Product Updated");
        }

        public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByNameAsync(string name)
        {
            return ServiceResponse<IEnumerable<GetProduct>>.Success(
                _mapper.Map<IEnumerable<GetProduct>>(await _unitOfWork.Products.GetByPropertyAsync("Name", name)),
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

        public async Task<ServiceResponse<IEnumerable<VendorProductRowDto>>> GetVendorProductsAsync(string vendorUserId)
        {
            var vendor = await ResolveVendorByUserIdAsync(vendorUserId);
            if (vendor == null)
                return ServiceResponse<IEnumerable<VendorProductRowDto>>.Failure("Vendor profile not found");

            var products = await _unitOfWork.Products.GetAllWithQueryAsync(q =>
                q.Include(p => p.Thumbnail)
                    .Where(p => p.Vendor.Id == vendor.Id)
                    .OrderBy(p => p.Name));

            var list = products ?? Enumerable.Empty<Product>();
            return ServiceResponse<IEnumerable<VendorProductRowDto>>.Success(
                _mapper.Map<IEnumerable<VendorProductRowDto>>(list),
                "Products retrieved successfully");
        }

        public async Task<ServiceResponse<bool>> SoftDeleteProductAsync(string productId, string vendorUserId)
        {
            var vendor = await ResolveVendorByUserIdAsync(vendorUserId);
            if (vendor == null)
                return ServiceResponse<bool>.Failure("Vendor profile not found");

            var batch = await _unitOfWork.Products.GetAllWithQueryAsync(q =>
                q.Include(p => p.Vendor).Where(p => p.Id == productId));
            var product = batch?.FirstOrDefault();
            if (product == null)
                return ServiceResponse<bool>.Failure("Product not found");

            if (product.Vendor?.Id != vendor.Id)
                return ServiceResponse<bool>.Failure("You do not own this product");

            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Products.UpdateAsync(product);
            var result = await _unitOfWork.CommitChangeAsync();

            return result > 0
                ? ServiceResponse<bool>.Success(true, "Product removed from catalog")
                : ServiceResponse<bool>.Failure("Could not update product");
        }
    }
}
