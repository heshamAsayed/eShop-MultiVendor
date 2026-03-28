namespace SwiftCart.Application.DTOs.Response
{
    public class ServiceResponse<T>
    {
        public bool IsSuccess { get; set; } = true;
        public string? Message { get; set; } = string.Empty;
        public T? Data { get; set; }

    }
}
