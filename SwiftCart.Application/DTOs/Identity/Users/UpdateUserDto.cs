namespace SwiftCart.Application.DTOs.Identity.Users
{
    public class UpdateUserDto
    {
        public string? FullName { get; set; } = string.Empty;
        public string? Passwrod { get; set; }
        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }

    }
}
