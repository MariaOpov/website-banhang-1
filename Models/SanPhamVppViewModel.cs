using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http; // <-- Cần cho IFormFile

namespace _FHS_Library_Management.Models // Đảm bảo namespace này đúng
{
    public class SanPhamVppViewModel
    {
        public int Id { get; set; }
        // === Dữ liệu cho bảng SanPhamVpp ===

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        public string TenSpvpp { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(1, int.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal GiaSpvpp { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại VPP")]
        public int IdloaiVpp { get; set; } // Khóa ngoại Loại VPP

        public int? ThuongHieuId { get; set; } // Khóa ngoại Thương hiệu
        public int? NhaSanXuatId { get; set; } // Khóa ngoại Nhà sản xuất

        public string? MoTaSpvpp { get; set; }
        public decimal? TrongLuongSpvpp { get; set; }

        // === Thuộc tính đặc biệt để NHẬN FILE ẢNH ===
        public IFormFile? ImageFile { get; set; }

        // === Dữ liệu cho bảng ChiTiet_SanPhamVPP ===
        public int? MauSacId { get; set; }
        public int? ChatLieuId { get; set; }

        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5")]
        public byte? DanhGiaSpvpp { get; set; } // byte khớp với TINYINT
    }
}