namespace TradeManager.API.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }

        public string Message { get; set; }

        public ApiResponse(int statusCode, string? message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetDefaultMessage(statusCode);
        }

        private static string GetDefaultMessage(int statusCode)
        {
            return statusCode switch
            {
                400 => "طلب غير صحيح",
                401 => "لازم تسجل دخول",
                403 => "مش مسموح لك",
                404 => "غير موجود",
                500 => "حصل خطأ في السيرفر",
                _ => "حصل خطأ"
            };
        }
    }
}