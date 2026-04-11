using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation
{
    public class ProductSearchService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductSearchService
    {
        public async Task<ProductSearchResultDto> SearchProductsAsync(ProductSearchQuery query, CancellationToken cancellationToken = default)
        {
            var normalized = NormalizeQuery(query);

            var categories = await _unitOfWork.Categories.GetAllAsync() ?? Array.Empty<Core.Entities.Categories.Category>();
            var categoryDtos = categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto { Id = c.Id, Name = c.Name })
                .ToList();

            var maxRow = await _unitOfWork.Products.GetAllWithQueryAsync(q =>
                q.OrderByDescending(p => p.Price).Take(1));
            var maxPrice = maxRow?.FirstOrDefault()?.Price ?? 0m;

            var allForBrands = await _unitOfWork.Products.GetAllWithQueryAsync(q => q);
            var availableBrands = (allForBrands ?? Array.Empty<Product>())
                .Where(p => !string.IsNullOrWhiteSpace(p.Brand))
                .Select(p => p.Brand!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(b => b, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var filtered = await _unitOfWork.Products.GetAllWithQueryAsync(q =>
            {
                IQueryable<Product> x = q
                    .Include(p => p.Category)
                    .Include(p => p.Vendor)
                    .Include(p => p.Thumbnail)
                    .Include(p => p.Reviews);

                if (!string.IsNullOrWhiteSpace(normalized.Keyword))
                {
                    var term = EscapeLike(normalized.Keyword!.Trim());
                    x = x.Where(p =>
                        EF.Functions.Like(p.Name, $"%{term}%") ||
                        EF.Functions.Like(p.Description, $"%{term}%"));
                }

                if (!string.IsNullOrWhiteSpace(normalized.CategoryId))
                    x = x.Where(p => p.Category != null && p.Category.Id == normalized.CategoryId);

                var brandFilters = BuildBrandFilters(normalized);
                if (brandFilters.Count > 0)
                    x = x.Where(p => p.Brand != null && brandFilters.Contains(p.Brand));

                if (normalized.MinPrice.HasValue)
                    x = x.Where(p => p.Price >= normalized.MinPrice.Value);

                if (normalized.MaxPrice.HasValue)
                    x = x.Where(p => p.Price <= normalized.MaxPrice.Value);

                if (normalized.MinRating.HasValue)
                {
                    var min = normalized.MinRating.Value;
                    x = x.Where(p => p.Reviews.Any() &&
                        p.Reviews.Average(r => (double)r.Rating) >= min);
                }

                return x;
            });

            var list = (filtered ?? Array.Empty<Product>()).ToList();

            list = ApplySort(list, normalized.SortBy).ToList();

            var total = list.Count;
            var pageSize = normalized.PageSize;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
            var page = Math.Min(normalized.Page, totalPages);
            if (page < 1) page = 1;

            var pageItems = list
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var products = pageItems.Select(MapToGetProduct).ToList();

            normalized.Page = page;

            return new ProductSearchResultDto
            {
                Products = products,
                TotalCount = total,
                TotalPages = totalPages,
                CurrentPage = page,
                AvailableBrands = availableBrands,
                AvailableCategories = categoryDtos,
                MaxAvailablePrice = maxPrice,
                Query = normalized
            };
        }

        private static ProductSearchQuery NormalizeQuery(ProductSearchQuery query)
        {
            var page = query.Page < 1 ? 1 : query.Page;
            var pageSize = query.PageSize is < 1 or > 48 ? 12 : query.PageSize;
            var sort = string.IsNullOrWhiteSpace(query.SortBy) ? "default" : query.SortBy.Trim().ToLowerInvariant();

            return new ProductSearchQuery
            {
                Keyword = query.Keyword,
                CategoryId = query.CategoryId,
                Brand = query.Brand,
                Brands = query.Brands?.Where(b => !string.IsNullOrWhiteSpace(b)).Select(b => b.Trim()).ToList() ?? new List<string>(),
                MinPrice = query.MinPrice,
                MaxPrice = query.MaxPrice,
                MinRating = query.MinRating is < 1 or > 5 ? null : query.MinRating,
                SortBy = sort,
                Page = page,
                PageSize = pageSize
            };
        }

        private static HashSet<string> BuildBrandFilters(ProductSearchQuery normalized)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(normalized.Brand))
                set.Add(normalized.Brand.Trim());
            foreach (var b in normalized.Brands)
                if (!string.IsNullOrWhiteSpace(b))
                    set.Add(b.Trim());
            return set;
        }

        private static IEnumerable<Product> ApplySort(IEnumerable<Product> source, string sortBy)
        {
            return sortBy switch
            {
                "price-asc" => source.OrderBy(p => p.Price).ThenBy(p => p.Name),
                "price-desc" => source.OrderByDescending(p => p.Price).ThenBy(p => p.Name),
                "newest" => source.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Name),
                _ => source.OrderBy(p => p.Name)
            };
        }

        private GetProduct MapToGetProduct(Product product)
        {
            var dto = _mapper.Map<GetProduct>(product);
            dto.CategoryId = product.Category?.Id ?? string.Empty;
            dto.CategoryName = product.Category?.Name ?? string.Empty;
            dto.SellerName = product.Vendor?.StoreName ?? string.Empty;
            dto.ThumbnailUrl = product.Thumbnail?.ResourceURL ?? string.Empty;
            dto.AverageRating = product.Reviews != null && product.Reviews.Count > 0
                ? product.Reviews.Average(r => r.Rating)
                : 0d;
            return dto;
        }

        private static string EscapeLike(string value)
        {
            return value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }
    }
}
