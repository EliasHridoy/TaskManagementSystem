namespace TaskManagement.Application.DTOs.Common
{
    public class BaseResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public BaseResponse(bool success = true, string message = null)
        {
            Success = success;
            Message = message;
        }
    }

    public class BaseResponse<T> : BaseResponse
    {
        public T Data { get; set; }

        public BaseResponse(T data, bool success = true, string message = null) : base(success, message)
        {
            Data = data;
        }
    }
}
