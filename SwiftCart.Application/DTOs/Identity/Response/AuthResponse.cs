namespace SwiftCart.Application.DTOs.Identity.Response
{
    public class AuthResponse
    {
        public bool IsAuthenticated { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresOn { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiration { get; set; }
        public GetUser? User { get; set; }
        public bool IsVendor { get; set; }
        public List<string>? Roles { get; set; }
    }
}

