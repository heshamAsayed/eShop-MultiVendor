namespace SwiftCart.Models.Identity
{
    public class AuthResponseModel
    {
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public int ExpiresIn { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
