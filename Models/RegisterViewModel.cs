using System.ComponentModel.DataAnnotations; // Cần cho các thuộc tính validation

namespace _FHS_Library_Management.Models // Đảm bảo namespace đúng
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Địa chỉ Email không hợp lệ")]
        public string Gmail { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập Tên người dùng")]
        [StringLength(100, ErrorMessage = "Tên người dùng không được quá 100 ký tự")]
        public string TenNguoiDung { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)] // Giúp input hiển thị dạng password
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string Password { get; set; } = null!;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")] // Nhãn hiển thị trên form
        [Compare("Password", ErrorMessage = "Mật khẩu và xác nhận mật khẩu không khớp.")] // So sánh với trường Password
        public string ConfirmPassword { get; set; } = null!;

        // Có thể thêm các trường khác nếu muốn thu thập khi đăng ký (ví dụ: Avatar)
        // public IFormFile? AvatarFile { get; set; } 
    }
}