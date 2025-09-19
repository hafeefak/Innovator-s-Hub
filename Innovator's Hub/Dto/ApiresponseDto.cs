namespace Innovator_s_Hub.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public ApiResponse() { }

        public ApiResponse(T data, string message = "", bool success = true)
        {
            Data = data;
            Message = message;
            Success = success;
        }

        public static ApiResponse<T> SuccessResponse(T data, string message = "") =>
            new ApiResponse<T>(data, message, true);

        public static ApiResponse<T> FailResponse(string message) =>
            new ApiResponse<T>(default, message, false);
    }
}
