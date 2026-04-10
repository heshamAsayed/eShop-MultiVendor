namespace SwiftCart.Application.DTOs.WishLists
{
    /// <summary>New DTO — result of CheckAvailabilityAsync, tells frontend whether item is now in stock.</summary>
    public class WishlistAvailabilityDto
    {
        public bool IsAvailable { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
