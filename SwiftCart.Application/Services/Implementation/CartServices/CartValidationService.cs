using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.CartServices
{
    /// <summary>
    /// خدمة التحقق والإصلاح الشاملة للـ Shopping Cart
    /// تتعامل مع:
    /// 1. التحقق من وجود Cart واحد فقط للمستخدم
    /// 2. دمج Carts متعددة إن وجدت
    /// 3. إنشاء Cart جديد إذا لم يكن موجوداً
    /// 4. حذف CartItems اليتيمة (المرتبطة بـ Cart/Product غير موجود)
    /// 5. تسجيل تفصيلي لكل الخطوات
    /// </summary>
    public class CartValidationService : ICartValidationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartValidationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public class CartValidationResult
        {
            public bool IsSuccess { get; set; }
            public string CartId { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public List<string> Actions { get; set; } = new();
            public int DuplicateCartsRemoved { get; set; }
            public int OrphanItemsRemoved { get; set; }
            public int CartItemsFixed { get; set; }
        }

        /// <summary>
        /// تحقق من صحة Cart المستخدم وأصلح أي مشاكل تلقائياً
        /// </summary>
        public async Task<CartValidationResult> ValidateAndFixUserCartAsync(string userId)
        {
            var result = new CartValidationResult();

            try
            {
                Console.WriteLine($"\n========== [CART VALIDATION] START ==========");
                Console.WriteLine($"[INFO] Validating cart for UserId: {userId}");

                // ========== Step 1: التحقق من وجود المستخدم ==========
                var user = await _unitOfWork.users.GetByIDAsync(userId);
                if (user == null)
                {
                    Console.WriteLine($"[ERROR] User not found: {userId}");
                    result.IsSuccess = false;
                    result.Message = $"User {userId} not found";
                    return result;
                }
                Console.WriteLine($"[✓] User found: {user.Email}");
                result.Actions.Add($"User verified: {user.Email}");

                // ========== Step 2: احصل على جميع Carts للمستخدم ==========
                var allCarts = await _unitOfWork.Carts.GetAllWithIncludesAsync(c => c.User);
                var userCarts = allCarts?.Where(c => c.User != null && c.User.Id == userId).ToList() ?? new List<Cart>();
                Console.WriteLine($"[INFO] Found {userCarts.Count} cart(s) for user");

                // ========== Step 3: معالجة الحالات المختلفة ==========
                Cart primaryCart = null;

                if (userCarts.Count == 0)
                {
                    // ❌ لا توجد أي Cart → أنشئ واحدة جديدة
                    Console.WriteLine($"[⚠️] No cart found - Creating new cart");
                    primaryCart = new Cart(user);
                    await _unitOfWork.Carts.AddAsync(primaryCart);
                    await _unitOfWork.CommitChangeAsync();
                    Console.WriteLine($"[✓] New cart created: {primaryCart.Id}");
                    result.Actions.Add($"Created new cart: {primaryCart.Id}");
                }
                else if (userCarts.Count == 1)
                {
                    // ✓ يوجد Cart واحد فقط
                    primaryCart = userCarts[0];
                    Console.WriteLine($"[✓] Valid: Single cart found: {primaryCart.Id}");
                    result.Actions.Add($"Valid single cart: {primaryCart.Id}");
                }
                else if (userCarts.Count > 1)
                {
                    // ⚠️ يوجد عدة Carts → دمجها في واحدة
                    Console.WriteLine($"[⚠️] Found {userCarts.Count} duplicate carts - MERGING");
                    primaryCart = userCarts[0];  // الـ Cart الأول هو الـ primary

                    // انقل كل CartItems من الـ Carts الأخرى إلى الـ primary cart
                    var allItems = await _unitOfWork.CartItems.GetAllWithIncludesAsync(i => i.Cart, i => i.Product);
                    var duplicateCartIds = userCarts.Skip(1).Select(c => c.Id).ToList();

                    foreach (var duplicateCartId in duplicateCartIds)
                    {
                        var itemsInDuplicateCart = allItems
                            ?.Where(i => i.Cart?.Id == duplicateCartId)
                            .ToList() ?? new List<CartItem>();

                        Console.WriteLine($"[INFO] Moving {itemsInDuplicateCart.Count} items from duplicate cart {duplicateCartId} to {primaryCart.Id}");

                        foreach (var item in itemsInDuplicateCart)
                        {
                            // تحقق من وجود Product في الـ primary cart بنفس الـ ProductId
                            var existingItem = allItems?.FirstOrDefault(i => 
                                i.Cart?.Id == primaryCart.Id && 
                                i.Product?.Id == item.Product?.Id
                            );

                            if (existingItem != null)
                            {
                                // Product موجود → أضف الـ Quantity
                                Console.WriteLine($"[INFO] Product {item.Product?.Id} exists in primary cart - adding quantities");
                                existingItem.IncreaseQuantity(item.Quantity);
                                _unitOfWork.CartItems.UpdateAsync(existingItem);
                            }
                            else
                            {
                                // Product جديد → انقله
                                item.Cart = primaryCart;
                                _unitOfWork.CartItems.UpdateAsync(item);
                                Console.WriteLine($"[INFO] Moved CartItem {item.Id} to primary cart");
                            }
                        }
                    }

                    // احذف الـ Carts المكررة
                    var duplicateCarts = userCarts.Skip(1).ToList();
                    foreach (var duplicateCart in duplicateCarts)
                    {
                        _unitOfWork.Carts.DeleteAsync(duplicateCart);
                        Console.WriteLine($"[✓] Deleted duplicate cart: {duplicateCart.Id}");
                        result.DuplicateCartsRemoved++;
                    }

                    await _unitOfWork.CommitChangeAsync();
                    result.Actions.Add($"Merged {duplicateCarts.Count} duplicate carts into {primaryCart.Id}");
                    Console.WriteLine($"[✓] Merged {duplicateCarts.Count} carts into {primaryCart.Id}");
                }

                // ========== Step 4: تنظيف CartItems اليتيمة ==========
                Console.WriteLine($"\n[INFO] Checking for orphan CartItems...");
                var cartItems = await _unitOfWork.CartItems.GetAllWithIncludesAsync(i => i.Cart, i => i.Product);
                var orphanItems = new List<CartItem>();

                foreach (var item in cartItems ?? new List<CartItem>())
                {
                    // تحقق من أن CartId مرتبط بـ Cart موجود
                    var cartExists = await _unitOfWork.Carts.GetByIDAsync(item.Cart?.Id);
                    
                    // تحقق من أن ProductId مرتبط بـ Product موجود
                    var productExists = await _unitOfWork.Products.GetByIDAsync(item.Product?.Id);

                    if (cartExists == null || productExists == null)
                    {
                        orphanItems.Add(item);
                        Console.WriteLine($"[⚠️] Orphan item found: CartId={item.Cart?.Id}, ProductId={item.Product?.Id}");
                    }
                }

                // احذف الـ orphan items
                if (orphanItems.Any())
                {
                    Console.WriteLine($"[INFO] Removing {orphanItems.Count} orphan CartItems");
                    foreach (var item in orphanItems)
                    {
                        _unitOfWork.CartItems.DeleteAsync(item);
                        Console.WriteLine($"[✓] Deleted orphan CartItem: {item.Id}");
                        result.OrphanItemsRemoved++;
                    }
                    await _unitOfWork.CommitChangeAsync();
                    result.Actions.Add($"Removed {orphanItems.Count} orphan CartItems");
                }

                // ========== Step 5: التحقق النهائي والملخص ==========
                Console.WriteLine($"\n[INFO] Final verification...");
                var finalCarts = (await _unitOfWork.Carts.GetAllWithIncludesAsync(c => c.User))
                    ?.Where(c => c.User != null && c.User.Id == userId)
                    .ToList() ?? new List<Cart>();

                var finalItems = (await _unitOfWork.CartItems.GetAllWithIncludesAsync(i => i.Cart, i => i.Cart.User, i => i.Product))
                    ?.Where(i => i.Cart != null && i.Cart.User != null && i.Cart.User.Id == userId)
                    .ToList() ?? new List<CartItem>();

                Console.WriteLine($"[✓] Final state:");
                Console.WriteLine($"    - Carts: {finalCarts.Count}");
                Console.WriteLine($"    - CartItems: {finalItems.Count}");
                if (finalItems.Any())
                {
                    Console.WriteLine($"    - Cart items breakdown:");
                    foreach (var item in finalItems)
                    {
                        Console.WriteLine($"        - Product: {item.Product?.Id}, Qty: {item.Quantity}, Total: {item.TotalPrice}");
                    }
                }

                result.IsSuccess = true;
                result.CartId = primaryCart?.Id;
                result.Message = $"Cart validation completed successfully. Cart ID: {primaryCart?.Id}, Items: {finalItems.Count}";
                result.Actions.Add($"Validation complete: {finalItems.Count} items in cart");

                Console.WriteLine($"\n========== [CART VALIDATION] SUCCESS ==========\n");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ERROR] CartValidationService Exception: {ex.Message}");
                Console.WriteLine($"[ERROR] Stack Trace: {ex.StackTrace}");
                
                result.IsSuccess = false;
                result.Message = $"Validation failed: {ex.Message}";
                result.Actions.Add($"ERROR: {ex.Message}");

                return result;
            }
        }

        /// <summary>
        /// تقرير شامل عن حالة Cart المستخدم (بدون تعديلات)
        /// </summary>
        public async Task<string> GenerateCartReportAsync(string userId)
        {
            var report = new System.Text.StringBuilder();
            report.AppendLine($"\n========== CART REPORT FOR USER: {userId} ==========");

            try
            {
                // الـ User
                var user = await _unitOfWork.users.GetByIDAsync(userId);
                if (user == null)
                {
                    report.AppendLine("[ERROR] User not found");
                    return report.ToString();
                }
                report.AppendLine($"[USER] {user.Email}");

                // الـ Carts
                var allCarts = await _unitOfWork.Carts.GetAllWithIncludesAsync(c => c.User);
                var userCarts = allCarts?.Where(c => c.User != null && c.User.Id == userId).ToList() ?? new List<Cart>();
                report.AppendLine($"[CARTS] Count: {userCarts.Count}");
                foreach (var cart in userCarts)
                {
                    report.AppendLine($"  - ID: {cart.Id}, UserId: {cart.User?.Id}");
                }

                // الـ CartItems
                var allItems = await _unitOfWork.CartItems.GetAllWithIncludesAsync(i => i.Cart, i => i.Cart.User, i => i.Product);
                var userItems = allItems?.Where(i => i.Cart != null && i.Cart.User != null && i.Cart.User.Id == userId).ToList() ?? new List<CartItem>();
                report.AppendLine($"[CART ITEMS] Count: {userItems.Count}");
                if (userItems.Any())
                {
                    report.AppendLine("  Items:");
                    foreach (var item in userItems)
                    {
                        report.AppendLine($"    - Product: {item.Product?.Id}, Qty: {item.Quantity}, Cart: {item.Cart?.Id}");
                    }
                }

                // الـ Issues
                var issues = new List<string>();
                if (userCarts.Count == 0) issues.Add("❌ No Cart found");
                if (userCarts.Count > 1) issues.Add($"❌ Multiple Carts ({userCarts.Count})");

                foreach (var item in userItems)
                {
                    if (item.Cart == null) issues.Add($"❌ CartItem {item.Id} has null Cart");
                    if (item.Product == null) issues.Add($"❌ CartItem {item.Id} has null Product");
                }

                if (issues.Any())
                {
                    report.AppendLine("[ISSUES]");
                    foreach (var issue in issues)
                    {
                        report.AppendLine($"  {issue}");
                    }
                }
                else
                {
                    report.AppendLine("[STATUS] ✓ All checks passed");
                }

                report.AppendLine("========== END REPORT ==========\n");
            }
            catch (Exception ex)
            {
                report.AppendLine($"[ERROR] {ex.Message}");
            }

            return report.ToString();
        }
    }
}
