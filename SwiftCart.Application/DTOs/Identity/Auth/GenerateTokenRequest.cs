namespace SwiftCart.Application.DTOs.Identity.Auth
{
    public class GenerateTokenRequest
    {
        public string Name { get; set; } = default!;
        public string UserId { get; set; } = default!;
        public string Email { get; set; } = default!;
        public IEnumerable<string> Roles { get; set; } = new List<string>();
    }

}
