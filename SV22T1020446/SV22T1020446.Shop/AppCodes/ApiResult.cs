namespace SV22T1020446.Shop.AppCodes
{
    public class ApiResult
    {
        public int Code { get; set; }
        public string Message { get; set; } = "";

        public ApiResult(int code, string message = "")
        {
            Code = code;
            Message = message;
        }
    }
}
