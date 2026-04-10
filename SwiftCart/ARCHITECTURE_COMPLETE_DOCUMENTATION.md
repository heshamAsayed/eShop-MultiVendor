# ??? SwiftCart E-Commerce Platform - Complete Architecture Documentation

**Project Version:** .NET 9 | **Last Updated:** 2024 | **Type:** Multi-layered MVC/Razor Pages E-Commerce Platform

---

## ?? TABLE OF CONTENTS
1. [Project Overview](#project-overview)
2. [Core Layer - Entities & Relationships](#core-layer)
3. [Application Layer - Services & Features](#application-layer)
4. [Web Layer - Controllers & Models](#web-layer)
5. [Dependency Injection & Service Container](#dependency-injection)
6. [Database Migrations & Exceptions](#migrations-exceptions)
7. [Design Patterns & Best Practices](#design-patterns)

---

## ?? PROJECT OVERVIEW

**SwiftCart** is a comprehensive e-commerce platform built with:
- **Architecture:** Multi-layered (Core, Application, Infrastructure, Presentation)
- **Patterns:** Repository Pattern, Unit of Work, CQRS with MediatR
- **Database:** Entity Framework Core with Migrations
- **Identity:** ASP.NET Core Identity with JWT Authentication
- **Validation:** Data Annotations & Custom Validators

**Technology Stack:**
- .NET 9 / C# 13
- Entity Framework Core 9.0
- MediatR (CQRS Pattern)
- AutoMapper
- JWT Authentication
- Entity Framework Migrations

---

## ??? CORE LAYER ARCHITECTURE

### Base Entities

#### `IdsEntity` (Base Class)
```csharp
public abstract class IdsEntity
{
    public string Id { get; set; } // GUID
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

#### `BaseEntity` (Abstract)
```csharp
public abstract class BaseEntity
{
    // General purpose properties
}
```

---

### ENTITY RELATIONSHIPS MAP

```
ApplicationUser (Identity)
??? HasMany: Orders
??? HasMany: CartItems (through Cart)
??? HasMany: Reviews (written by)
??? HasMany: ReviewReplies (written by)
??? HasMany: WishlistItems
??? HasOne: VendorProfile (if vendor)
??? HasMany: RefreshTokens

Product
??? HasOne: Category
??? HasOne: Vendor (VendorProfile)
??? HasMany: CartItems (in carts)
??? HasMany: WishlistItems
??? HasMany: Reviews
??? HasMany: Specifications
??? HasMany: ProductItems
??? HasOne: Resources (thumbnail)

Review (Products.Comments)
??? HasOne: Product
??? HasOne: ApplicationUser (reviewer)
??? HasMany: ReviewReplies (nested)

ReviewReply (Products.Comments)
??? HasOne: Review (parent)
??? HasOne: ApplicationUser (replier)
??? HasMany: ReviewReplies (secondary replies)

Cart
??? HasOne: ApplicationUser
??? HasMany: CartItems

CartItem
??? HasOne: Cart
??? HasOne: Product
??? Quantity: int

Order
??? HasOne: ApplicationUser
??? HasOne: PaymentStatus (enum)
??? HasOne: OrderStatus (enum)
??? HasMany: OrderItems

OrderItem
??? HasOne: Order
??? HasOne: Product
??? Quantity: int
??? Price: decimal (snapshot)

Category
??? HasMany: Products
??? Description: string

Wishlist
??? HasOne: ApplicationUser
??? HasMany: Products (junction table)

VendorProfile
??? HasOne: ApplicationUser
??? HasMany: Products (vendor's products)

Offer
??? Discount percentage
??? StartDate & EndDate
??? Description

Subscribe
??? Email subscription
??? Timestamp

Resources (Assets)
??? ResourceURL: string
??? HasMany uses (Products, etc.)
??? Type: enum
```

---

## ?? CORE ENTITIES DETAILED STRUCTURE

### Identity Entities

#### `ApplicationUser` (Identity.ApplicationUser)
```csharp
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }

    // Navigation Properties
    public ICollection<Cart> Carts { get; set; }
    public ICollection<Order> Orders { get; set; }
    public ICollection<Review> Reviews { get; set; }
    public ICollection<ReviewReply> ReviewReplies { get; set; }
    public ICollection<Wishlist> Wishlists { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; }
    public VendorProfile VendorProfile { get; set; }
}
```

#### `VendorProfile` (Identity.VendorProfile)
```csharp
public class VendorProfile : IdsEntity
{
    public string UserId { get; set; }
    public string StoreName { get; set; }
    public string Description { get; set; }
    public string PhoneNumber { get; set; }
    public string Location { get; set; }

    // Navigation
    public ApplicationUser User { get; set; }
    public ICollection<Product> Products { get; set; }
}
```

#### `RefreshToken` (Identity.RefreshToken)
```csharp
public class RefreshToken : IdsEntity
{
    public string Token { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; }

    // Navigation
    public ApplicationUser User { get; set; }
}
```

---

### Product Entities

#### `Product` (Products.Product)
```csharp
public class Product : IdsEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int Sold { get; set; }
    public string Brand { get; set; }
    public string CategoryId { get; set; }
    public int Rate { get; set; } // 1-5
    public string VendorId { get; set; } // Foreign Key

    // Navigation Properties
    public Category Category { get; set; }
    public VendorProfile Vendor { get; set; }
    public ICollection<CartItem> CartItems { get; set; }
    public ICollection<WishlistItem> WishlistItems { get; set; }
    public ICollection<Review> Reviews { get; set; }
    public ICollection<Specifications> Specifications { get; set; }
    public ICollection<ProductItem> ProductItems { get; set; }
    public Resources Thumbnail { get; set; }
}
```

#### `Category` (Categories.Category)
```csharp
public class Category : IdsEntity
{
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    public ICollection<Product> Products { get; set; }
}
```

#### `Specifications` (Products.Specifications)
```csharp
public class Specifications : IdsEntity
{
    public string ProductId { get; set; }
    public string Key { get; set; } // e.g., "Color", "Size"
    public string Value { get; set; } // e.g., "Red", "Large"

    // Navigation
    public Product Product { get; set; }
}
```

#### `ProductItem` (Products.ProductItem)
```csharp
public class ProductItem : IdsEntity
{
    public string ProductId { get; set; }
    public int SKU { get; set; }
    public string ItemValue { get; set; } // Variant value

    // Navigation
    public Product Product { get; set; }
}
```

#### `Resources` (Common.Resources)
```csharp
public class Resources : IdsEntity
{
    public string ResourceURL { get; set; }
    public string ResourceType { get; set; } // Image, Video, etc.
    public DateTime UploadedAt { get; set; }
}
```

---

### Review Entities

#### `Review` (Products.Comments.Review)
```csharp
public class Review : IdsEntity
{
    public string ProductId { get; set; }
    public string UserId { get; set; }
    public int Rating { get; set; } // 1-5 (REQUIRED)
    public string Comment { get; set; }

    // Navigation Properties
    public Product Product { get; set; }
    public ApplicationUser User { get; set; }
    public ICollection<ReviewReply> Replies { get; set; } = new List<ReviewReply>();

    // Constructor with validation
    public Review(Product product, ApplicationUser user, int rating, string comment)
    {
        ValidateRating(rating); // Throws if invalid
        Product = product;
        User = user;
        Rating = rating;
        Comment = comment;
    }

    private void ValidateRating(int rate)
    {
        if (rate < 1 || rate > 5)
            throw new ArgumentOutOfRangeException(nameof(rate), "Rating must be 1-5");
    }
}
```

#### `ReviewReply` (Products.Comments.ReviewReply)
```csharp
public class ReviewReply : IdsEntity
{
    public string ReviewId { get; set; }
    public string UserId { get; set; }
    public string Comment { get; set; }
    public DateTime? UpdatedAt { get; set; } // For edits

    // Navigation Properties
    public Review Review { get; set; }
    public ApplicationUser User { get; set; }
    public ICollection<ReviewReply> Replies { get; set; } = new List<ReviewReply>(); // Secondary replies

    // Constructor
    public ReviewReply(Review review, ApplicationUser user, string comment)
    {
        Review = review;
        User = user;
        Comment = comment;
        CreatedAt = DateTime.UtcNow;
    }

    // Edit method
    public void EditReply(string comment)
    {
        Comment = comment;
        UpdatedAt = DateTime.UtcNow;
    }

    // Add nested reply
    public void AddSecondaryReply(ReviewReply reply)
    {
        Replies.Add(reply);
    }
}
```

---

### Cart & Order Entities

#### `Cart` (Cart.Cart)
```csharp
public class Cart : IdsEntity
{
    public string UserId { get; set; }
    public decimal TotalPrice { get; set; }

    // Navigation
    public ApplicationUser User { get; set; }
    public ICollection<CartItem> CartItems { get; set; }
}
```

#### `CartItem` (Cart.CartItem)
```csharp
public class CartItem : IdsEntity
{
    public string CartId { get; set; }
    public string ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }

    // Navigation
    public Cart Cart { get; set; }
    public Product Product { get; set; }
}
```

#### `Order` (Orders.Order)
```csharp
public class Order : IdsEntity
{
    public string UserId { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } // enum-like (Pending, Shipped, Delivered)
    public string PaymentStatus { get; set; } // enum-like (Paid, Pending, Failed)
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser User { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
}
```

#### `OrderItem` (Orders.OrderItem)
```csharp
public class OrderItem : IdsEntity
{
    public string OrderId { get; set; }
    public string ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; } // Price snapshot at order time
    public decimal TotalPrice { get; set; }

    // Navigation
    public Order Order { get; set; }
    public Product Product { get; set; }
}
```

---

### Wishlist & Subscription Entities

#### `Wishlist` (Cart.WishList.Wishlist)
```csharp
public class Wishlist : IdsEntity
{
    public string UserId { get; set; }
    public bool IsAvailable { get; set; } = true;

    // Navigation
    public ApplicationUser User { get; set; }
    public ICollection<Product> Products { get; set; } // Many-to-Many
}
```

#### `Offer` (SubscribeOffers.Offer)
```csharp
public class Offer : IdsEntity
{
    public string OfferName { get; set; }
    public string Description { get; set; }
    public decimal DiscountPercentage { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
}
```

#### `Subscribe` (SubscribeOffers.Subscribe)
```csharp
public class Subscribe : IdsEntity
{
    public string Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
}
```

---

## ?? REPOSITORY PATTERN & INTERFACES

### Core Interfaces

#### `IGenericRepository<TEntity>` (Base CRUD)
```csharp
public interface IGenericRepository<TEntity> where TEntity : class
{
    // Read Operations
    Task<TEntity> GetByIDAsync(string id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<IEnumerable<TEntity>> GetAllWithIncludesAsync(params Expression<Func<TEntity, object>>[] includes);
    Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);

    // Write Operations
    Task AddAsync(TEntity entity);
    Task AddRangeAsync(IEnumerable<TEntity> entities);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    void DeleteRange(IEnumerable<TEntity> entities);
}
```

#### `IUnitOfWork` (Coordinator)
```csharp
public interface IUnitOfWork : IDisposable
{
    // Repository Properties
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Cart> Carts { get; }
    IGenericRepository<CartItem> CartItems { get; }
    IGenericRepository<Order> Orders { get; }
    IGenericRepository<OrderItem> OrderItems { get; }
    IGenericRepository<Review> Reviews { get; }
    IGenericRepository<ReviewReply> ReviewReplies { get; }
    IGenericRepository<Wishlist> Wishlists { get; }
    IGenericRepository<ApplicationUser> Users { get; }
    IGenericRepository<Offer> Offers { get; }
    IGenericRepository<Subscribe> Subscribes { get; }
    IGenericRepository<Specifications> Specifications { get; }
    IGenericRepository<ProductItem> ProductItems { get; }
    IGenericRepository<VendorProfile> VendorProfiles { get; }

    // Commit
    Task<int> CommitChangeAsync();
}
```

#### `IQueryRepo & ICommandRepo` (CQRS Pattern)
```csharp
public interface IQueryRepo<TEntity> where TEntity : class
{
    Task<TEntity> FindByIdAsync(string id);
    Task<IEnumerable<TEntity>> FindAllAsync();
}

public interface ICommandRepo<TEntity> where TEntity : class
{
    Task CreateAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(string id);
}
```

---

## ?? APPLICATION LAYER ARCHITECTURE

### Service Container (Dependency Injection Setup)

#### `ServiceContainer.cs` (DependencyInjection)
```csharp
public static class ServiceContainer
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Services Registration
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductItemService, ProductItemService>();
        services.AddScoped<ISpecificationsService, SpecificationsService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IOfferService, OfferService>();
        services.AddScoped<ISubscribeService, SubscribeService>();
        services.AddScoped<IVendorProfileService, VendorProfileService>();

        // JWT Provider
        services.AddScoped<IJwtProvider, JwtProvider>();

        // AutoMapper
        services.AddAutoMapper(typeof(ServiceContainer));

        // MediatR (CQRS)
        services.AddMediatR(config => 
            config.RegisterServicesFromAssemblies(typeof(ServiceContainer).Assembly));

        return services;
    }
}
```

---

### SERVICE INTERFACES & IMPLEMENTATIONS

#### `IProductService` Interface
```csharp
public interface IProductService
{
    // Get Operations
    Task<ServiceResponse<IEnumerable<GetProduct>>> GetAllProductsAsync();
    Task<ServiceResponse<GetProduct>> GetProductByIdAsync(string id);
    Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByCategoryAsync(string categoryId);
    Task<ServiceResponse<IEnumerable<GetProduct>>> GetProductsByVendorAsync(string vendorId);
    Task<ServiceResponse<GetProduct>> GetProductDetailsAsync(string productId); // with reviews

    // Search & Filter
    Task<ServiceResponse<IEnumerable<GetProduct>>> SearchProductsAsync(string query);
    Task<ServiceResponse<IEnumerable<GetProduct>>> FilterProductsAsync(ProductFilter filter);

    // Create/Update/Delete
    Task<ServiceResponse<string>> CreateProductAsync(CreateProduct createDto);
    Task<ServiceResponse<string>> UpdateProductAsync(string id, UpdateProduct updateDto);
    Task<ServiceResponse<bool>> DeleteProductAsync(string id);

    // Batch Operations
    Task<ServiceResponse<bool>> UpdateStockAsync(string productId, int quantity);
}
```

#### `ProductService` Implementation
```csharp
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ServiceResponse<IEnumerable<GetProduct>>> GetAllProductsAsync()
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllWithIncludesAsync(
                p => p.Category,
                p => p.Vendor,
                p => p.Thumbnail,
                p => p.Reviews
            );

            if (products == null || !products.Any())
                return ServiceResponse<IEnumerable<GetProduct>>.Success(new List<GetProduct>());

            var mapped = _mapper.Map<IEnumerable<GetProduct>>(products);
            return ServiceResponse<IEnumerable<GetProduct>>.Success(mapped);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching products: {ex.Message}");
            return ServiceResponse<IEnumerable<GetProduct>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<ServiceResponse<GetProduct>> GetProductByIdAsync(string id)
    {
        try
        {
            var product = await _unitOfWork.Products.GetByIDAsync(id);

            if (product == null)
                throw new ProductNotFoundException($"Product with ID {id} not found");

            var mapped = _mapper.Map<GetProduct>(product);
            return ServiceResponse<GetProduct>.Success(mapped);
        }
        catch (ProductNotFoundException ex)
        {
            return ServiceResponse<GetProduct>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching product {id}: {ex.Message}");
            return ServiceResponse<GetProduct>.Failure($"Error: {ex.Message}");
        }
    }

    // ... other methods follow same pattern
}
```

---

#### `IReviewService` Interface
```csharp
public interface IReviewService
{
    // Get Operations
    Task<ServiceResponse<GetReviewDto>> GetReviewByIdAsync(string id);
    Task<ServiceResponse<IEnumerable<GetReviewDto>>> GetProductReviewsAsync(string productId);
    Task<ServiceResponse<IEnumerable<GetReviewDto>>> GetUserReviewsAsync(string userId);

    // Create/Update/Delete
    Task<ServiceResponse<GetReviewDto>> CreateReviewAsync(string userId, CreateReviewDto reviewDto);
    Task<ServiceResponse<GetReviewDto>> CreateReplyAsync(string userId, CreateReviewReplyDto replyDto);
    Task<ServiceResponse<bool>> UpdateReviewAsync(string userId, UpdateReviewDto updateDto);
    Task<ServiceResponse<bool>> UpdateReplyAsync(string userId, UpdateReviewReplyDto replyDto);
    Task<ServiceResponse<bool>> DeleteReviewAsync(string userId, string reviewId);
    Task<ServiceResponse<bool>> DeleteReplyAsync(string userId, string replyId);

    // Rating Aggregation
    Task<ServiceResponse<decimal>> GetProductAverageRatingAsync(string productId);
}
```

#### `ReviewService` Implementation
```csharp
public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ReviewService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ServiceResponse<GetReviewDto>> CreateReviewAsync(string userId, CreateReviewDto reviewDto)
    {
        try
        {
            // Validate Product
            var product = await _unitOfWork.Products.GetByIDAsync(reviewDto.ProductId);
            if (product == null)
                return ServiceResponse<GetReviewDto>.Failure("Product not found");

            // Validate User
            var user = await _unitOfWork.Users.GetByIDAsync(userId);
            if (user == null)
                return ServiceResponse<GetReviewDto>.Failure("User not found");

            // Create Review with validation
            var review = new Review(product, user, reviewDto.Rating, reviewDto.Comment);

            await _unitOfWork.Reviews.AddAsync(review);
            var result = await _unitOfWork.CommitChangeAsync();

            if (result > 0)
                return ServiceResponse<GetReviewDto>.Success(_mapper.Map<GetReviewDto>(review), "Review created");

            return ServiceResponse<GetReviewDto>.Failure("Failed to create review");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating review: {ex.Message}");
            return ServiceResponse<GetReviewDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<ServiceResponse<GetReviewDto>> CreateReplyAsync(string userId, CreateReviewReplyDto replyDto)
    {
        try
        {
            // Get parent review
            var review = await _unitOfWork.Reviews.GetByIDAsync(replyDto.ReviewId);
            if (review == null)
                return ServiceResponse<GetReviewDto>.Failure("Review not found");

            // Get user
            var user = await _unitOfWork.Users.GetByIDAsync(userId);
            if (user == null)
                return ServiceResponse<GetReviewDto>.Failure("User not found");

            // Create reply
            var reply = new ReviewReply(review, user, replyDto.Comment);
            review.AddReply(reply);

            await _unitOfWork.CommitChangeAsync();

            return ServiceResponse<GetReviewDto>.Success(_mapper.Map<GetReviewDto>(reply), "Reply created");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating reply: {ex.Message}");
            return ServiceResponse<GetReviewDto>.Failure($"Error: {ex.Message}");
        }
    }

    // ... other methods
}
```

---

#### `ICartService` Interface
```csharp
public interface ICartService
{
    // Cart Operations
    Task<ServiceResponse<GetCartDto>> GetCartAsync(string userId);
    Task<ServiceResponse<GetCartDto>> AddToCartAsync(string userId, string productId, int quantity);
    Task<ServiceResponse<GetCartDto>> RemoveFromCartAsync(string userId, string cartItemId);
    Task<ServiceResponse<GetCartDto>> UpdateCartItemAsync(string userId, string cartItemId, int quantity);
    Task<ServiceResponse<bool>> ClearCartAsync(string userId);

    // Cart Queries
    Task<ServiceResponse<int>> GetCartItemsCountAsync(string userId);
    Task<ServiceResponse<decimal>> GetCartTotalAsync(string userId);
}
```

---

#### `IOrderService` Interface
```csharp
public interface IOrderService
{
    // Order Operations
    Task<ServiceResponse<GetOrderDto>> CreateOrderAsync(string userId, CreateOrderDto orderDto);
    Task<ServiceResponse<GetOrderDto>> GetOrderByIdAsync(string orderId);
    Task<ServiceResponse<IEnumerable<GetOrderDto>>> GetUserOrdersAsync(string userId);
    Task<ServiceResponse<bool>> UpdateOrderStatusAsync(string orderId, string status);
    Task<ServiceResponse<bool>> UpdatePaymentStatusAsync(string orderId, string paymentStatus);
}
```

---

#### `IAuthService` Interface
```csharp
public interface IAuthService
{
    // Authentication
    Task<ServiceResponse<AuthResponse>> LoginAsync(LoginUserDto loginDto);
    Task<ServiceResponse<AuthResponse>> RegisterAsync(RegisterUserDto registerDto);
    Task<ServiceResponse<bool>> LogoutAsync(string userId);

    // Token Management
    Task<ServiceResponse<AuthResponse>> RefreshTokenAsync(string refreshToken);
    Task<ServiceResponse<bool>> ValidateTokenAsync(string token);
}
```

---

### DTO STRUCTURE (Application Layer)

#### Request DTOs
```csharp
// Product DTOs
CreateProduct { ProductId, Name, Description, Price, Stock, Brand, CategoryId, VendorId }
UpdateProduct { ProductId, Name, Description, Price, Stock, Brand, CategoryId }
CreateSpecificationsDto { ProductId, Key, Value }
UpdateSpecificationsDto { Id, Key, Value }

// Review DTOs
CreateReviewDto { ProductId, UserId, Rating (1-5), Comment }
CreateReviewReplyDto { ReviewId, UserId, Comment }
UpdateReviewDto { Id, Rating?, Comment? }
UpdateReviewReplyDto { Id, Comment }

// Cart DTOs
CreateCartDto { UserId }
CreateCartItemDto { CartId, ProductId, Quantity }
UpdateCartItemDto { CartItemId, Quantity }

// Order DTOs
CreateOrderDto { UserId, ShippingAddress, PaymentMethod }
CreateOrderItemDto { ProductId, Quantity, UnitPrice }

// Category DTOs
CreateCategory { Name, Description }
UpdateCategory { Id, Name, Description }

// Auth DTOs
LoginUserDto { Email, Password }
RegisterUserDto { Email, Password, FullName, ConfirmPassword }
```

---

## ?? WEB LAYER ARCHITECTURE

### Controllers with CQRS/MediatR

#### `ProductController`
```csharp
[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IReviewService _reviewService;
    private readonly IMapper _mapper;

    // GET: /product
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _mediator.Send(new ProductQuery());
        return View(_mapper.Map<List<GetProducts>>(result.Data));
    }

    // GET: /product/details/{id}
    [HttpGet("Details/{id}")]
    public async Task<IActionResult> Details(string id)
    {
        var result = await _mediator.Send(new DetailsQuery { Id = id });
        var mapped = _mapper.Map<GetProducts>(result.Data);

        // Fetch reviews separately
        var reviews = await _reviewService.GetProductReviewsAsync(id);
        mapped.reviews = _mapper.Map<List<GetReviewModel>>(reviews.Data);

        return View(mapped);
    }

    // GET: /product/category/{categoryId}
    [HttpGet("Category/{categoryId}")]
    public async Task<IActionResult> GetByCategory(string categoryId)
    {
        var result = await _mediator.Send(new GetProductsByCategoryQuery { CategoryId = categoryId });
        return View(_mapper.Map<List<GetProducts>>(result.Data));
    }

    // POST: /product/review
    [HttpPost("review")]
    [Authorize]
    public async Task<IActionResult> AddReview([FromBody] CreateReviewModel model)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var dto = _mapper.Map<CreateReviewDto>(model);

        var result = await _reviewService.CreateReviewAsync(userId, dto);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
```

---

#### `CartController`
```csharp
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICartService _cartService;

    // GET: /cart
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var result = await _mediator.Send(new GetCartQuery { UserId = userId });
        return View(_mapper.Map<GetCartModel>(result.Data));
    }

    // POST: /cart/add
    [HttpPost("add")]
    public async Task<IActionResult> AddToCart([FromBody] CreateCartItemModel model)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var result = await _mediator.Send(new AddToCartCommand { UserId = userId, ... });
        return Ok(result);
    }

    // DELETE: /cart/remove/{itemId}
    [HttpDelete("remove/{itemId}")]
    public async Task<IActionResult> RemoveItem(string itemId)
    {
        var result = await _mediator.Send(new RemoveFromCartCommand { ItemId = itemId });
        return Ok(result);
    }
}
```

---

#### `OrderController`
```csharp
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IOrderService _orderService;

    // GET: /order/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(string id)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery { Id = id });
        return Ok(result);
    }

    // GET: /order/user/{userId}
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserOrders(string userId)
    {
        var result = await _mediator.Send(new GetUserOrdersQuery { UserId = userId });
        return Ok(result);
    }

    // POST: /order/create
    [HttpPost("create")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderModel model)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var result = await _mediator.Send(new CreateOrderCommand { ... });
        return Ok(result);
    }
}
```

---

### CQRS Features (MediatR Handlers)

#### Query Pattern Example
```csharp
// Query Definition
public class ProductQuery : IRequest<ServiceResponse<IEnumerable<Product>>>
{
    public string CategoryId { get; set; }
}

// Handler
public class ProductHandler : IRequestHandler<ProductQuery, ServiceResponse<IEnumerable<Product>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public async Task<ServiceResponse<IEnumerable<Product>>> Handle(ProductQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var products = string.IsNullOrEmpty(request.CategoryId)
                ? await _unitOfWork.Products.GetAllAsync()
                : await _unitOfWork.Products.FindAsync(p => p.CategoryId == request.CategoryId);

            return ServiceResponse<IEnumerable<Product>>.Success(products);
        }
        catch (Exception ex)
        {
            return ServiceResponse<IEnumerable<Product>>.Failure(ex.Message);
        }
    }
}
```

#### Command Pattern Example
```csharp
// Command Definition
public class AddToCartCommand : IRequest<ServiceResponse<GetCartDto>>
{
    public string UserId { get; set; }
    public string ProductId { get; set; }
    public int Quantity { get; set; }
}

// Handler
public class AddToCartHandler : IRequestHandler<AddToCartCommand, ServiceResponse<GetCartDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public async Task<ServiceResponse<GetCartDto>> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Get or create cart
            var cart = await _unitOfWork.Carts.FindAsync(c => c.UserId == request.UserId);

            if (cart == null)
            {
                cart = new Cart { UserId = request.UserId };
                await _unitOfWork.Carts.AddAsync(cart);
            }

            // Add item
            var cartItem = new CartItem 
            { 
                CartId = cart.Id,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };

            await _unitOfWork.CartItems.AddAsync(cartItem);
            await _unitOfWork.CommitChangeAsync();

            var mapped = _mapper.Map<GetCartDto>(cart);
            return ServiceResponse<GetCartDto>.Success(mapped, "Item added to cart");
        }
        catch (Exception ex)
        {
            return ServiceResponse<GetCartDto>.Failure(ex.Message);
        }
    }
}
```

---

## ??? MODEL MAPPING STRATEGY

### Profile Mapping (Application Layer)

```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product Mappings
        CreateMap<Product, GetProduct>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Vendor.User.UserName))
            .ForMember(dest => dest.ThumbnailUrl, opt => opt.MapFrom(src => src.Thumbnail.ResourceURL))
            .ReverseMap();

        // Review Mappings (Entity -> DTO)
        CreateMap<Review, GetReviewDto>()
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product.Id))
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

        CreateMap<ReviewReply, GetReviewReplyDto>()
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User.FullName))
            .ReverseMap();

        // Cart Mappings
        CreateMap<Cart, GetCartDto>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems));

        CreateMap<CartItem, GetCartItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.Product.Thumbnail.ResourceURL));

        // Order Mappings
        CreateMap<Order, GetOrderDto>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));
    }
}
```

### Web Layer Mapping

```csharp
public class WebLayerDTOsMappingProfile : Profile
{
    public WebLayerDTOsMappingProfile()
    {
        // DTO -> Model (reverse mapping for views)
        CreateMap<GetReviewDto, GetReviewModel>().ReverseMap();
        CreateMap<GetReviewReplyDto, GetReviewReplyModel>().ReverseMap();
        CreateMap<CreateReviewDto, CreateReviewModel>().ReverseMap();
        CreateMap<CreateReviewReplyDto, CreateReviewReplyModel>().ReverseMap();
        CreateMap<UpdateReviewDto, UpdateReviewModel>().ReverseMap();
        CreateMap<UpdateReviewReplyDto, UpdateReviewReplyModel>().ReverseMap();

        // Product Model Mapping
        CreateMap<GetProduct, GetProducts>().ReverseMap();

        // Cart Model Mapping
        CreateMap<GetCartDto, GetCartModel>().ReverseMap();
        CreateMap<GetCartItemDto, GetCartItemModel>().ReverseMap();
    }
}
```

---

## ?? EXCEPTION HANDLING

### Custom Exceptions

```csharp
// ProductNotFoundException
public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(string message) : base(message) { }
}

// CartItemException
public class CartItemException : Exception
{
    public CartItemException(string message) : base(message) { }
}

// InvalidOperationException (stock, etc.)
```

### Global Exception Handling

```csharp
public class GlobalExceptionMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ProductNotFoundException ex)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (CartItemException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { error = "Internal server error" });
        }
    }
}
```

---

## ?? DATABASE MIGRATIONS

### Entity Framework Core Setup

```csharp
// In Program.cs
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("SwiftCart.Infrastructure")
    )
);

// Migration Commands
// dotnet ef migrations add InitialCreate -p SwiftCart.Infrastructure
// dotnet ef database update -p SwiftCart.Infrastructure

// Apply migrations in code
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}
```

### Migration Conventions
- **Naming:** `YYYYMMDD_Description`
- **Location:** `Migrations/` folder in Infrastructure project
- **Snapshots:** Auto-generated `ContextModelSnapshot.cs`
- **Keys:** GUID (string) for most entities
- **Relationships:** Configured in Entity Framework Configurations

---

## ?? AUTHENTICATION & AUTHORIZATION

### JWT Token Implementation

```csharp
public interface IJwtProvider
{
    string GenerateToken(ApplicationUser user);
    RefreshToken GenerateRefreshToken();
    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
}

public class JwtProvider : IJwtProvider
{
    private readonly IConfiguration _configuration;

    public string GenerateToken(ApplicationUser user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email)
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
```

---

## ?? DATA FLOW EXAMPLES

### Complete Product Review Flow

```
1. User Views Product Details
   ?? ProductController.Details(productId)
      ?? DetailsQuery ? DetailsHandler ? Gets Product with Reviews
      ?? ReviewService.GetProductReviewsAsync()
         ?? IUnitOfWork.Reviews.GetAllWithIncludesAsync()
         ?? Maps Review entities to GetReviewDto (with nested replies)

2. User Submits Review
   ?? ProductController.AddReview([FromBody] CreateReviewModel)
      ?? Map to CreateReviewDto
      ?? ReviewService.CreateReviewAsync(userId, dto)
         ?? Validates Product & User
         ?? new Review(product, user, rating, comment)
         ?? Validates rating (1-5)
         ?? IUnitOfWork.Reviews.AddAsync(review)
         ?? IUnitOfWork.CommitChangeAsync()

3. User Views Replies
   ?? ReviewReply entities are nested in Review.Replies
      ?? Auto-mapped by AutoMapper in GetReviewDto
         ?? Returns with UpdatedAt timestamp if edited

4. User Edits Reply
   ?? ReviewService.UpdateReplyAsync(userId, updateDto)
      ?? Gets ReviewReply by ID
      ?? reply.EditReply(newComment) // Sets UpdatedAt
      ?? Commits changes
```

### Complete Cart Flow

```
1. User Adds Product to Cart
   ?? AddToCartCommand (userId, productId, quantity)
      ?? Handler: AddToCartHandler
      ?? Gets or creates Cart
      ?? Validates Product exists and has stock
      ?? Creates CartItem
      ?? CommitChangeAsync() ? Updates Cart.TotalPrice

2. User Views Cart
   ?? GetCartQuery(userId)
      ?? Handler: GetCartHandler
      ?? Gets Cart with includes (CartItems, Product, Category)
      ?? Maps to GetCartDto

3. User Updates Quantity
   ?? UpdateCartItemCommand(cartItemId, newQuantity)
      ?? Validates stock availability
      ?? Updates CartItem.Quantity
      ?? Recalculates Cart.TotalPrice

4. User Proceeds to Checkout
   ?? Creates Order from Cart
      ?? Creates Order & OrderItems (with price snapshots)
      ?? Reduces Product.Stock
      ?? Clears Cart
```

---

## ?? SERVICE METHOD NAMING CONVENTIONS

```
Get/Fetch:      GetProductByIdAsync, FetchAllProducts
Create:         CreateReviewAsync, AddToCartAsync
Update:         UpdateProductAsync, UpdateOrderStatus
Delete:         DeleteReviewAsync, RemoveFromCart
Find/Search:    FindProductsByCategory, SearchProducts
Check/Validate: IsProductInStock, ValidateReview
Calculate:      CalculateCartTotal, GetAverageRating
```

---

## ??? QUICK REFERENCE

### Adding New Feature (Product Type Example)

1. **Core Layer:**
   ```csharp
   public class ProductType : IdsEntity 
   {
       public string Name { get; set; }
       // Navigation: ICollection<Product> Products
   }
   ```

2. **Configuration:**
   ```csharp
   public class ProductTypeConfiguration : IEntityTypeConfiguration<ProductType>
   {
       public void Configure(EntityTypeBuilder<ProductType> builder)
       {
           builder.HasKey(x => x.Id);
           builder.HasMany(x => x.Products).WithOne(p => p.ProductType);
       }
   }
   ```

3. **DTOs:**
   ```csharp
   public class CreateProductTypeDto { public string Name { get; set; } }
   public class GetProductTypeDto { public string Id { get; set; } public string Name { get; set; } }
   ```

4. **Service:**
   ```csharp
   public interface IProductTypeService 
   {
       Task<ServiceResponse<GetProductTypeDto>> CreateAsync(CreateProductTypeDto dto);
       Task<ServiceResponse<IEnumerable<GetProductTypeDto>>> GetAllAsync();
   }
   ```

5. **Mapping:**
   ```csharp
   CreateMap<ProductType, GetProductTypeDto>().ReverseMap();
   ```

6. **Controller:**
   ```csharp
   [HttpPost] 
   public async Task<IActionResult> Create([FromBody] CreateProductTypeDto dto)
   {
       // Use service/MediatR
   }
   ```

---

## ? PROJECT CHECKLIST

- ? Multi-layer architecture (Core, Application, Infrastructure, Web)
- ? Repository Pattern with Unit of Work
- ? CQRS with MediatR
- ? JWT Authentication
- ? Entity Framework Core Migrations
- ? AutoMapper for DTO/Model mapping
- ? Global Exception Handling
- ? Dependency Injection Container
- ? Service Interfaces & Implementations
- ? Custom Validators
- ? Logging (ILogger)
- ? Navigation Properties with relationships
- ? Async/Await throughout
- ? ServiceResponse wrapper pattern

---

**This documentation covers the complete backend architecture of SwiftCart. Any AI assistant reading this should understand the entire codebase structure, relationships, and can continue development without examining individual code files.**
