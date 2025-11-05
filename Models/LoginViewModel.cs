using System.ComponentModel.DataAnnotations;

namespace _FHS_Library_Management.Models // Đảm bảo namespace đúng
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Địa chỉ Email không hợp lệ")]
        public string Gmail { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name = "Remember me?")] // Nhãn cho checkbox "Ghi nhớ đăng nhập"
        public bool RememberMe { get; set; } // Thêm checkbox "Ghi nhớ đăng nhập"
    }
}