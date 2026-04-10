using SwiftCart.Application.Services.Implementation.CartServices;

namespace SwiftCart.Application.Services.Interfaces.CartServices
{
    public interface ICartValidationService
    {
        /// <summary>
        /// تحقق من صحة Cart المستخدم وأصلح أي مشاكل
        /// </summary>
        Task<CartValidationService.CartValidationResult> ValidateAndFixUserCartAsync(string userId);

        /// <summary>
        /// تقرير شامل عن حالة Cart المستخدم بدون تعديلات
        /// </summary>
        Task<string> GenerateCartReportAsync(string userId);
    }
}
