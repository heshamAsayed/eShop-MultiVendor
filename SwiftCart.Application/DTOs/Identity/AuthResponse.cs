namespace SwiftCart.Application.DTOs.Identity
{
    public class AuthResponse
    {
        public bool IsAuthenticated { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresOn { get; set; }
        public GetUser? User { get; set; }
        public bool IsVendor { get; set; }

    }
}
