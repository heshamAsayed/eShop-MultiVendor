namespace SwiftCart.Application.DTOs.Product
{
    public class CreateSpecificationsDto
    {
        public string ProductItemId { get; set; } = string.Empty;
        public string SpecKey { get; set; } = string.Empty;
        public string SpecValue { get; set; } = string.Empty;
    }
}
