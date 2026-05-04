using System.ComponentModel.DataAnnotations;

namespace SV22T1020446.Shop.Models
{
    public class ProfileEditViewModel
    {
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Tên khách hàng không được để trống")]
        public string CustomerName { get; set; } = "";

        [Required(ErrorMessage = "Tên giao dịch không được để trống")]
        public string ContactName { get; set; } = "";

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Province { get; set; } = "";
    }
}
