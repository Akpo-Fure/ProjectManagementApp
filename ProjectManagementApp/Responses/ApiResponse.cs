public class ApiResponse<T>
{
    public bool Success { get; set; }
    public required string Message { get; set; }
    public T? Data { get; set; }
    public int StatusCode { get; set; }

    public string? StackTrace { get; set; } 

    public static ApiResponse<T> SuccessResponse(T data, string message = "Success", int code = 200)
        => new() { Success = true, Message = message, Data = data, StatusCode = code };

    public static ApiResponse<T> ErrorResponse(string message, int code = 400, string? stackTrace = null)
        => new() { Success = false, Message = message, Data = default, StatusCode = code, StackTrace = stackTrace };
}
