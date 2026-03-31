namespace SwiftCart.Application.DTOs.Response
{
    public class ServiceResponse<T>
    {
        public bool IsSuccess { get; set; } = true;
        public string? Message { get; set; } = string.Empty;
        public T? Data { get; set; }

    }

    //public class ServiceResponse<T>
    //{
    //    public bool IsSuccess { get; set; } = true;
    //    public string? Message { get; set; } = string.Empty;
    //    public T? Data { get; set; }
    //    public List<string>? Errors { get; set; } = new(); // قائمة بالأخطاء بالتفصيل

    //    public static ServiceResponse<T> Success(T data, string message = "Success")
    //        => new() { IsSuccess = true, Data = data, Message = message };

    //    public static ServiceResponse<T> Failure(string message, List<string>? errors = null)
    //        => new() { IsSuccess = false, Message = message, Errors = errors ?? new List<string>() };
    //}
}
