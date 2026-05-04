namespace SV22T1020446.Admin
{
    /// <summary>
    /// L?p bi?u di?n k?t qu? khi g?i Api
    /// </summary>
    public class ApiResult
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        public ApiResult(int code, string message ) 
        { 
            Code = code;
            Message = message;     
        }
        /// <summary>
        /// 0: L?i / ho?c không thành công, l?n hõn 0: thành công
        /// </summary>
        public int Code { get; set; }
        public string Message { get; set; }
    }
}
