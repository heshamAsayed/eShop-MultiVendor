namespace SwiftCart.Application.DTOs.Identity.Users
{
    public class ChangePasswordDto
    {

        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Compare("NewPassword")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
    public class ResetPasswordDto
    {
        public string Email { get; set; } = default!;
        public string NewPassword { get; set; } = default!;
        public string token { get; set; } = default!;
    }
}
