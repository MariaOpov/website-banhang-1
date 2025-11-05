using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace _FHS_Library_Management.Models
{
    public class EditProfileViewModel
    {
        // Id sẽ ẩn đi để website biết bạn đang sửa ai (nhưng thật ra là chính bạn)
        public int Id { get; set; }

        // Hiển thị email (thường không cho sửa trực tiếp)
        // Với Gmail, website sẽ lấy từ db và không cho sửa
        [Display(Name = "Email")]
        public string Gmail { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập tên người dùng")]
        [StringLength(100)]
        [Display(Name = "Tên người dùng")]
        public string TenNguoiDung { get; set; } = null!;

        // Người dùng có quyền nhập giới thiệu hay không
        [Display(Name = "Giới thiệu bản thân")]
        public string? GioiThieu { get; set; }

        // Upload ảnh đại diện
        [Display(Name = "Ảnh đại diện")]
        public IFormFile? AvatarFile {  get; set; }

        // Lưu ảnh hiện tại
        public string? CurrentAvatar { get; set; }
    }
}
