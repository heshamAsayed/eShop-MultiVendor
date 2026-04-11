namespace SwiftCart.Models.Identity
{
    public class VendorHomeModel
    {
        public string StoreName { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}
