using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Application.Services.Interfaces.Orders;
using SwiftCart.Application.Services.Interfaces.Reviews;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Infrastructure.Persistence.SeedData
{
    public interface IDataSeederService
    {
        Task SeedAllDataAsync();
    }

    public class DataSeederService : IDataSeederService
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IReviewService _reviewService;
        private readonly ICategoryService _categoryService;

        public DataSeederService(
            AppDBContext context,
            UserManager<ApplicationUser> userManager,
            IProductService productService,
            IOrderService orderService,
            IReviewService reviewService,
            ICategoryService categoryService)
        {
            _context = context;
            _userManager = userManager;
            _productService = productService;
            _orderService = orderService;
            _reviewService = reviewService;
            _categoryService = categoryService;
        }

        public async Task SeedAllDataAsync()
        {
            // Check if data already exists
            if (await _context.categories.AnyAsync() && await _context.Products.AnyAsync())
                return;

            const string pwd = "Test@1234";

            // Seed roles
            await SeedRolesAsync();

            // Seed categories
            var categories = await SeedCategoriesAsync();

            // Seed resources
            var resources = await SeedResourcesAsync();

            // Seed users (vendors and buyers)
            var (vendors, buyers) = await SeedUsersAsync(pwd);

            // Seed products using ProductService
            var products = await SeedProductsAsync(vendors, categories, resources);

            // Seed cart items
            await SeedCartItemsAsync(buyers, products);

            // Seed wishlist items
            await SeedWishlistItemsAsync(buyers, products);

            // Seed orders using OrderService
            await SeedOrdersAsync(buyers, products);

            // Seed reviews and replies using ReviewService
            await SeedReviewsAsync(buyers, products);

            // Seed offers and subscriptions
            await SeedOffersAndSubscriptionsAsync(products, categories);

            Console.WriteLine("Seed data completed successfully!");
        }

        private async Task SeedRolesAsync()
        {
            var roles = new[] { "Vender", "User" };
            foreach (var roleName in roles)
            {
                if (!await _context.Roles.AnyAsync(r => r.Name == roleName))
                {
                    _context.Roles.Add(new IdentityRole(roleName)
                    {
                        Id = Guid.NewGuid().ToString(),
                        NormalizedName = roleName.ToUpperInvariant()
                    });
                }
            }
            await _context.SaveChangesAsync();
            Console.WriteLine("✓ Roles seeded");
        }

        private async Task<List<Category>> SeedCategoriesAsync()
        {
            var categories = new List<Category>
            {
                new("Electronics", "Phones, laptops and electronic devices", "📱", "https://images.unsplash.com/photo-1498049794561-7780e7231661?w=800"),
                new("Fashion", "Clothing, shoes and accessories", "👕", "https://images.unsplash.com/photo-1445205170230-053b83016050?w=800"),
                new("Home & Kitchen", "Furniture and home appliances", "🏠", "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=800"),
                new("Sports", "Sports equipment and fitness gear", "⚽", "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800"),
                new("Books", "Books, novels and references", "📚", "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=800"),
                new("Beauty", "Skincare and fragrances", "💄", "https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=800"),
                new("Toys & Games", "Children and family games", "🧸", "https://images.unsplash.com/photo-1558060370-d644479cb6f7?w=800"),
                new("Automotive", "Car accessories and tools", "🚗", "https://images.unsplash.com/photo-1492144534655-ae79c964c9d7?w=800"),
                new("Gaming", "Gaming devices and accessories", "🎮", "https://images.unsplash.com/photo-1612287230202-1ff1d85d1bdf?w=800"),
                new("Smart Home", "Smart home devices", "🏡", "https://images.unsplash.com/photo-1558618047-3c8c76ca5d8e?w=800"),
            };

            var existingNames = await _context.categories
                .Select(c => c.Name)
                .ToListAsync();

            var missingCategories = categories
                .Where(c => !existingNames.Contains(c.Name))
                .ToList();

            if (missingCategories.Count > 0)
            {
                await _context.categories.AddRangeAsync(missingCategories);
                await _context.SaveChangesAsync();
                Console.WriteLine($"✓ {missingCategories.Count} categories seeded");
            }
            else
            {
                Console.WriteLine($"✓ Categories already exist ({existingNames.Count})");
            }

            return await _context.categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        private async Task<List<Resources>> SeedResourcesAsync()
        {
            var resources = new List<Resources>
            {
                new("https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=800", true),
                new("https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=800", true),
                new("https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?w=800", true),
                new("https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=800", true),
                new("https://images.unsplash.com/photo-1546868871-7041f2a55e12?w=800", true),
                new("https://images.unsplash.com/photo-1484704849700-f032a568e944?w=800", true),
                new("https://images.unsplash.com/photo-1593642634367-d91a135587b5?w=800", true),
                new("https://images.unsplash.com/photo-1488590528505-98d2b5aba04b?w=800", true),
                new("https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=800", true),
                new("https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800", true),
                new("https://images.unsplash.com/photo-1595950653106-6c9ebd614d3a?w=800", true),
                new("https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=800", true),
                new("https://images.unsplash.com/photo-1541099649105-f69ad21f3246?w=800", true),
                new("https://images.unsplash.com/photo-1591047139829-d91aecb6caea?w=800", true),
                new("https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=800", true),
            };

            var existingUrls = await _context.Resources
                .Select(r => r.ResourceURL)
                .ToListAsync();

            var missingResources = resources
                .Where(r => !existingUrls.Contains(r.ResourceURL))
                .ToList();

            if (missingResources.Count > 0)
            {
                await _context.Resources.AddRangeAsync(missingResources);
                await _context.SaveChangesAsync();
                Console.WriteLine($"✓ {missingResources.Count} resources seeded");
            }
            else
            {
                Console.WriteLine($"✓ Resources already exist ({existingUrls.Count})");
            }

            return await _context.Resources
                .AsNoTracking()
                .OrderBy(r => r.ResourceURL)
                .ToListAsync();
        }

        private async Task<(List<ApplicationUser> vendors, List<ApplicationUser> buyers)> SeedUsersAsync(string password)
        {
            var vendorEmails = new[]
            {
                 ("ahmed.tech@swift.com",  "Ahmed Electronics", "01001234501", "Ahmed Electronics Store"),
				("sara.fashion@swift.com","Sara Fashion",       "01001234502", "Sara Fashion Boutique"),
				("omar.home@swift.com",   "Omar Home",          "01001234503", "Omar Home & Kitchen"),
				("karim.sports@swift.com","Karim Sports",       "01001234504", "Karim Sports Gear"),
				("nour.books@swift.com",  "Nour Books",         "01001234505", "Nour Books & Beauty"),
            };

            foreach (var (email, name, phone, storeName) in vendorEmails)
            {
                var user = await EnsureUserAsync(email, name, phone, password, "Vender");
                if (user == null)
                    continue;

                EnsureVendorProfile(user, storeName, phone);
            }

            var buyerEmails = new[]
            {
                ("mohamed@swift.com", "Mohamed Ali", "01009876501"),
                ("fatma@swift.com", "Fatma Hassan", "01009876502"),
                ("youssef@swift.com", "Youssef Khaled", "01009876503"),
                ("layla@swift.com", "Layla Ibrahim", "01009876504"),
                ("khaled@swift.com", "Khaled Samir", "01009876505"),
            };

            foreach (var (email, name, phone) in buyerEmails)
            {
                await EnsureUserAsync(email, name, phone, password, "User");
            }

            await _context.SaveChangesAsync();

            var vendors = await LoadUsersAsync(vendorEmails.Select(v => v.Item1));
            var buyers = await LoadUsersAsync(buyerEmails.Select(b => b.Item1));

            Console.WriteLine($"✓ {vendors.Count} vendors and {buyers.Count} buyers seeded");
            return (vendors, buyers);
        }

        private async Task<List<GetProduct>> SeedProductsAsync(List<ApplicationUser> vendors, List<Category> categories, List<Resources> resources)
        {
            if (vendors.Count == 0 || categories.Count == 0 || resources.Count == 0)
                return new List<GetProduct>();

            var existingProductsResponse = await _productService.GetProductsAsync();
            var existingProducts = existingProductsResponse.IsSuccess && existingProductsResponse.Data != null
                ? existingProductsResponse.Data.ToList()
                : new List<GetProduct>();

            var products = new List<GetProduct>();
            var productsByName = existingProducts.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);
            var vendorIndex = 0;
            var categoryByName = categories.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
            var vendorsWithProfiles = vendors
                .Where(v => v.VendorProfile != null)
                .ToList();

            if (vendorsWithProfiles.Count == 0)
            {
                Console.WriteLine("Failed to seed products: no vendor profiles were found for seeded vendor users");
                return products;
            }

            var productData = new[]
            {
                ("iPhone 16 Pro Max", "Latest Apple phone with A18 Pro chip and 48MP camera", 67999m, 45, "Electronics", "Apple"),
                ("Samsung Galaxy S24 Ultra", "Samsung flagship with 200MP camera and S-Pen", 52000m, 30, "Electronics", "Samsung"),
                ("Nike Air Max 270", "Comfortable running shoes with Max Air cushioning", 3200m, 120, "Fashion", "Nike"),
                ("Adidas Ultraboost 24", "Running shoes with BOOST technology", 2800m, 95, "Fashion", "Adidas"),
                ("Premium Cotton T-Shirt", "High quality Egyptian cotton t-shirt", 299m, 400, "Fashion", "SwiftWear"),
                ("Nespresso Vertuo Plus", "Coffee machine with Centrifusion technology", 4500m, 55, "Home & Kitchen", "Nespresso"),
                ("Vitamix 5200 Blender", "Professional blender with 7-year warranty", 6800m, 30, "Home & Kitchen", "Vitamix"),
                ("Bowflex SelectTech 552", "Adjustable dumbbells 2-24kg", 3200m, 45, "Sports", "Bowflex"),
                ("Manduka PRO Yoga Mat", "Premium yoga mat with lifetime warranty", 850m, 180, "Sports", "Manduka"),
                ("Atomic Habits - James Clear", "Bestselling book about building good habits", 180m, 600, "Books", "Dar Kanz"),
                ("Think and Grow Rich", "Classic motivation book", 150m, 500, "Books", "Jarir"),
                ("Charlotte Tilbury Magic Cream", "Luxury face cream 50ml", 1800m, 80, "Beauty", "Charlotte Tilbury"),
                ("NARS Orgasm Blush Palette", "Classic blush palette", 950m, 100, "Beauty", "NARS"),
                ("LEGO Technic Ferrari 488", "1677-piece LEGO set", 1800m, 40, "Toys & Games", "LEGO"),
                ("Ravensburger World Map 1000pc", "High-quality puzzle", 350m, 160, "Toys & Games", "Ravensburger"),
                ("Meguiar's Car Care Kit", "Complete car care set", 650m, 210, "Automotive", "Meguiar's"),
                ("Xbox Series X 1TB", "Next-gen gaming console", 22000m, 20, "Gaming", "Microsoft"),
                ("Logitech G Pro X Superlight 2", "Professional gaming mouse", 2200m, 60, "Gaming", "Logitech"),
                ("Amazon Echo Dot 5th Gen", "Smart speaker", 1200m, 100, "Smart Home", "Amazon"),
                ("Google Nest Thermostat", "Smart thermostat", 2500m, 45, "Smart Home", "Google"),
            };

			foreach (var (name, description, price, stock, categoryName, brand) in productData)
			{
                if (productsByName.TryGetValue(name, out var existingProduct))
                {
                    products.Add(existingProduct);
                    vendorIndex++;
                    continue;
                }

                if (!categoryByName.TryGetValue(categoryName, out var category))
                {
                    Console.WriteLine($"Failed to create product {name}: category '{categoryName}' not found");
                    vendorIndex++;
                    continue;
                }

				var vendor = vendorsWithProfiles[vendorIndex % vendorsWithProfiles.Count];
				var resourceIndex = vendorIndex % resources.Count;
                var sellerId = vendor.VendorProfile?.Id;

                if (string.IsNullOrWhiteSpace(sellerId))
                {
                    Console.WriteLine($"Failed to create product {name}: seller profile not found for vendor '{vendor.Email}'");
                    vendorIndex++;
                    continue;
                }

				var createProductDto = new CreateProduct
				{
					Name = name,
					Description = description,
					Price = price,
					Stock = stock,
					Brand = brand,
					CategoryId = category.Id,
					SellerId = sellerId,
					ThumbnailUrl = resources[resourceIndex].ResourceURL
				};

                var result = await _productService.CreateProduct(createProductDto);

                if (result.IsSuccess && result.Data != null)
                {
                    products.Add(result.Data);
                    productsByName[result.Data.Name] = result.Data;
                }
                else
                {
                    var errors = result.Errors != null && result.Errors.Count > 0
                        ? $" ({string.Join(", ", result.Errors)})"
                        : string.Empty;
                    Console.WriteLine($"Failed to create product {name}: {result.Message}{errors}");
                }

                vendorIndex++;
            }

            await _context.SaveChangesAsync();
            Console.WriteLine($"✓ {products.Count} products seeded");
            return products;
        }

        private async Task SeedCartItemsAsync(List<ApplicationUser> buyers, List<GetProduct> products)
        {
            if (buyers.Count == 0 || products.Count == 0)
                return;

            var buyerByEmail = buyers.ToDictionary(b => b.Email!, StringComparer.OrdinalIgnoreCase);
            var productByName = await _context.Products
                .Where(p => products.Select(x => x.Id).Contains(p.Id))
                .ToDictionaryAsync(p => p.Name, StringComparer.OrdinalIgnoreCase);

            var cartSeeds = new[]
            {
                ("mohamed@swift.com", "iPhone 16 Pro Max", 1),
                ("mohamed@swift.com", "Premium Cotton T-Shirt", 2),
                ("fatma@swift.com", "Samsung Galaxy S24 Ultra", 1),
                ("fatma@swift.com", "Nespresso Vertuo Plus", 1),
                ("youssef@swift.com", "Nike Air Max 270", 1),
                ("youssef@swift.com", "Manduka PRO Yoga Mat", 2),
                ("layla@swift.com", "Think and Grow Rich", 1),
                ("khaled@swift.com", "Meguiar's Car Care Kit", 2),
            };

            foreach (var (buyerEmail, productName, quantity) in cartSeeds)
            {
                if (!buyerByEmail.TryGetValue(buyerEmail, out var buyer) || buyer.Cart == null)
                    continue;

                if (!productByName.TryGetValue(productName, out var product))
                    continue;

                if (buyer.Cart.CartItems.Any(ci => ci.Product?.Id == product.Id))
                    continue;

                buyer.Cart.AddItem(product, quantity);
            }

            await _context.SaveChangesAsync();
            Console.WriteLine($"✓ Cart items seeded for {buyers.Count} buyers");
        }

        private async Task SeedWishlistItemsAsync(List<ApplicationUser> buyers, List<GetProduct> products)
        {
            if (buyers.Count == 0 || products.Count == 0)
                return;

            var buyerByEmail = buyers.ToDictionary(b => b.Email!, StringComparer.OrdinalIgnoreCase);
            var productByName = await _context.Products
                .Where(p => products.Select(x => x.Id).Contains(p.Id))
                .ToDictionaryAsync(p => p.Name, StringComparer.OrdinalIgnoreCase);

            var wishlistSeeds = new[]
            {
                ("mohamed@swift.com", "Samsung Galaxy S24 Ultra"),
                ("mohamed@swift.com", "Adidas Ultraboost 24"),
                ("fatma@swift.com", "Vitamix 5200 Blender"),
                ("fatma@swift.com", "NARS Orgasm Blush Palette"),
                ("youssef@swift.com", "Atomic Habits - James Clear"),
                ("youssef@swift.com", "Logitech G Pro X Superlight 2"),
                ("layla@swift.com", "LEGO Technic Ferrari 488"),
                ("layla@swift.com", "Charlotte Tilbury Magic Cream"),
                ("khaled@swift.com", "Amazon Echo Dot 5th Gen"),
                ("khaled@swift.com", "Google Nest Thermostat"),
            };

            foreach (var (buyerEmail, productName) in wishlistSeeds)
            {
                if (!buyerByEmail.TryGetValue(buyerEmail, out var buyer) || buyer.Wishlist == null)
                    continue;

                if (!productByName.TryGetValue(productName, out var product))
                    continue;

                if (buyer.Wishlist.Products.Any(p => p.Id == product.Id))
                    continue;

                buyer.Wishlist.Products.Add(product);
            }

            await _context.SaveChangesAsync();
            Console.WriteLine($"✓ Wishlist items seeded for {buyers.Count} buyers");
        }

        private async Task SeedOrdersAsync(List<ApplicationUser> buyers, List<GetProduct> products)
        {
            if (buyers.Count == 0 || products.Count == 0)
                return;

            var buyerByEmail = buyers.ToDictionary(b => b.Email!, StringComparer.OrdinalIgnoreCase);
            var productByName = products.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);
            var orderCount = 0;

            var orderSeeds = new[]
            {
                ("mohamed@swift.com", "123 Main Street, Cairo", new[] { ("iPhone 16 Pro Max", 1), ("Premium Cotton T-Shirt", 2) }),
                ("fatma@swift.com", "45 Nile Street, Cairo", new[] { ("Samsung Galaxy S24 Ultra", 1), ("Nespresso Vertuo Plus", 1) }),
                ("youssef@swift.com", "78 University Street, Mansoura", new[] { ("Nike Air Max 270", 1), ("Manduka PRO Yoga Mat", 2) }),
            };

            foreach (var (buyerEmail, shippingAddress, items) in orderSeeds)
            {
                if (!buyerByEmail.TryGetValue(buyerEmail, out var buyer))
                    continue;

                var orderItems = new List<CreateOrderItemDto>();
                foreach (var (productName, quantity) in items)
                {
                    if (!productByName.TryGetValue(productName, out var product))
                        continue;

                    orderItems.Add(new CreateOrderItemDto
                    {
                        ProductId = product.Id,
                        Quantity = quantity
                    });
                }

                if (orderItems.Count == 0)
                    continue;

                var createOrder = new CreateOrderDto
                {
                    UserId = buyer.Id,
                    Items = orderItems,
                    ShippingAddress = shippingAddress
                };

                var orderResult = await _orderService.CreateOrderAsync(buyer.Id, createOrder);
                if (orderResult.IsSuccess)
                    orderCount++;
            }

            await _context.SaveChangesAsync();
            Console.WriteLine($"✓ {orderCount} orders seeded");
        }

        private async Task SeedReviewsAsync(List<ApplicationUser> buyers, List<GetProduct> products)
        {
            if (buyers.Count == 0 || products.Count == 0)
                return;

            var buyerByEmail = buyers.ToDictionary(b => b.Email!, StringComparer.OrdinalIgnoreCase);
            var productByName = products.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);
            var reviewCount = 0;

            var reviewsData = new[]
            {
                (productName: "iPhone 16 Pro Max", buyerEmail: "mohamed@swift.com", rating: 5, comment: "Best phone ever! Amazing camera and performance."),
                (productName: "iPhone 16 Pro Max", buyerEmail: "fatma@swift.com", rating: 4, comment: "Great phone but expensive. Worth the price though."),
                (productName: "Nike Air Max 270", buyerEmail: "mohamed@swift.com", rating: 5, comment: "Very comfortable shoes for daily use. Highly recommended!"),
                (productName: "Premium Cotton T-Shirt", buyerEmail: "youssef@swift.com", rating: 5, comment: "Excellent quality t-shirt. Great value for money."),
                (productName: "Atomic Habits - James Clear", buyerEmail: "layla@swift.com", rating: 5, comment: "This book changed my life! Highly recommended."),
                (productName: "NARS Orgasm Blush Palette", buyerEmail: "fatma@swift.com", rating: 4, comment: "Great makeup product. Lasts all day."),
                (productName: "Xbox Series X 1TB", buyerEmail: "khaled@swift.com", rating: 5, comment: "Amazing gaming console. Worth every penny."),
            };

            foreach (var (productName, buyerEmail, rating, comment) in reviewsData)
            {
                if (!productByName.TryGetValue(productName, out var product))
                    continue;

                if (!buyerByEmail.TryGetValue(buyerEmail, out var buyer))
                    continue;

                var createReviewDto = new CreateReviewDto
                {
                    ProductId = product.Id,
                    UserId = buyer.Id,
                    Rating = rating,
                    Comment = comment
                };

                var result = await _reviewService.CreateReviewAsync(buyer.Id, createReviewDto);
                if (result.IsSuccess) reviewCount++;
            }

            await _context.SaveChangesAsync();
            Console.WriteLine($"✓ {reviewCount} reviews seeded");
        }

        private Task SeedOffersAndSubscriptionsAsync(List<GetProduct> products, List<Category> categories)
        {
            if (products.Count == 0)
                return Task.CompletedTask;

            // Note: Offers and Subscriptions would require their respective services
            // For now, this is a placeholder showing where they would be seeded
            Console.WriteLine("✓ Offers and subscriptions (placeholder for future service integration)");
            return Task.CompletedTask;
        }

        private async Task<ApplicationUser?> EnsureUserAsync(string email, string fullName, string phone, string password, string role)
        {
            var user = await _context.Users
                .Include(u => u.Cart)
                    .ThenInclude(c => c.CartItems)
                        .ThenInclude(ci => ci.Product)
                .Include(u => u.Wishlist)
                    .ThenInclude(w => w.Products)
                .Include(u => u.VendorProfile)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                var newUser = new ApplicationUser(email, fullName)
                {
                    PhoneNumber = phone,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                var createResult = await _userManager.CreateAsync(newUser, password);
                if (!createResult.Succeeded)
                {
                    Console.WriteLine($"Failed to create user {email}: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                    return null;
                }

                user = await _context.Users
                    .Include(u => u.Cart)
                    .Include(u => u.Wishlist)
                    .Include(u => u.VendorProfile)
                    .FirstOrDefaultAsync(u => u.Id == newUser.Id);
            }

            if (user == null)
                return null;

            var shouldUpdate = false;
            if (!string.Equals(user.FullName, fullName, StringComparison.Ordinal))
            {
                user.FullName = fullName;
                shouldUpdate = true;
            }

            if (!string.Equals(user.PhoneNumber, phone, StringComparison.Ordinal))
            {
                user.PhoneNumber = phone;
                shouldUpdate = true;
            }

            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                shouldUpdate = true;
            }

            if (!user.PhoneNumberConfirmed)
            {
                user.PhoneNumberConfirmed = true;
                shouldUpdate = true;
            }

            if (string.IsNullOrWhiteSpace(user.SecurityStamp))
            {
                user.SecurityStamp = Guid.NewGuid().ToString();
                shouldUpdate = true;
            }

            if (shouldUpdate)
            {
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    Console.WriteLine($"Failed to update user {email}: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");
                }
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains(role))
            {
                var addToRoleResult = await _userManager.AddToRoleAsync(user, role);
                if (!addToRoleResult.Succeeded)
                {
                    Console.WriteLine($"Failed to add role '{role}' to {email}: {string.Join(", ", addToRoleResult.Errors.Select(e => e.Description))}");
                }
            }

            if (user.Cart == null)
            {
                user.Cart = new SwiftCart.Core.Entities.Carts.Cart(user);
                _context.Carts.Add(user.Cart);
            }

            if (user.Wishlist == null)
            {
                user.Wishlist = new SwiftCart.Core.Entities.WishList.Wishlist(user);
                _context.WishLists.Add(user.Wishlist);
            }

            return user;
        }

        private void EnsureVendorProfile(ApplicationUser user, string storeName, string phone)
        {
            if (user.VendorProfile == null)
            {
                var vendorProfile = new VendorProfile(user, storeName)
                {
                    IsApproved = true,
                    PhoneNumber = phone
                };
                _context.VendorProfiles.Add(vendorProfile);
                user.VendorProfile = vendorProfile;
                return;
            }

            user.VendorProfile.StoreName = storeName;
            user.VendorProfile.PhoneNumber = phone;
            user.VendorProfile.IsApproved = true;
            user.VendorProfile.IsRejected = false;
        }

        private async Task<List<ApplicationUser>> LoadUsersAsync(IEnumerable<string> emails)
        {
            var emailSet = emails.ToHashSet(StringComparer.OrdinalIgnoreCase);
            return await _context.Users
                .Include(u => u.Cart)
                    .ThenInclude(c => c.CartItems)
                        .ThenInclude(ci => ci.Product)
                .Include(u => u.Wishlist)
                    .ThenInclude(w => w.Products)
                .Include(u => u.VendorProfile)
                .Where(u => u.Email != null && emailSet.Contains(u.Email))
                .ToListAsync();
        }
    }
}
