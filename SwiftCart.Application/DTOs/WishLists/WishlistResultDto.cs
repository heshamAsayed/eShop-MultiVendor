namespace SwiftCart.Application.DTOs.WishLists
{
    /// <summary>New DTO — result of AddToWishlistAsync, carries message + outcome flag.</summary>
    public class WishlistResultDto
    {
        public bool IsAddedToWishlist { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
