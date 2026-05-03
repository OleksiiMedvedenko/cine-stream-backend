namespace Models.Response
{
    public class ApiResponse<T>
    {
        public bool Succeeded { get; set; }
        public string? Error { get; set; } = string.Empty;
        public string? Message { get; set; } = string.Empty;
        public T Data { get; set; }

        public ApiResponse()
        {
        }

        public ApiResponse(T data)
        {
            Succeeded = true;
            Message = null;
            Error = null;
            Data = data;
        }
    }
}
