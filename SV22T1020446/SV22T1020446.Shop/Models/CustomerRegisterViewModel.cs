using System.ComponentModel.DataAnnotations;

namespace SV22T1020446.Shop.Models
{
    public class CustomerRegisterViewModel
    {
        [Required(ErrorMessage = "Tên khách hàng không được để trống")]
        public string CustomerName { get; set; } = "";

        [Required(ErrorMessage = "Tên giao dịch không được để trống")]
        public string ContactName { get; set; } = "";

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string Password { get; set; } = "";

        [Compare("Password", ErrorMessage = "Xác nhận mật khẩu không khớp")]
        public string ConfirmPassword { get; set; } = "";

        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Province { get; set; } = "";
    }
}
