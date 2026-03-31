using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Subscribes
{
    public class GetSubscribeDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime SubscribedAt { get; set; }
        public bool IsSubscribe { get; set; }
        public string? UserId { get; set; }
        public string? CategoryId { get; set; }
    }
}
