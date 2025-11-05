using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http; // <-- Cần cho IFormFile

namespace _FHS_Library_Management.Models
{
    public class SachViewModel
    {
        // === Dùng cho Edit ===
        public int Id { get; set; }

        // === Dữ liệu cho bảng Sach ===
        [Required(ErrorMessage = "Vui lòng nhập tên sách")]
        public string TenSach { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(1, int.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal GiaBan { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        public int TheLoaiId { get; set; } // Khóa ngoại Thể loại

        public int? TacGiaId { get; set; } // Khóa ngoại Tác giả
        public int? NhaXuatBanId { get; set; } // Khóa ngoại NXB

        public string? MoTa { get; set; }
        public decimal? TrongLuong { get; set; }

        // === Thuộc tính nhận file ảnh ===
        public IFormFile? ImageFile { get; set; }
        public string? CurrentHinhAnh { get; set; } // Dùng cho Edit: lưu tên ảnh cũ

        // === Dữ liệu cho bảng ChiTiet_Sach ===
        public int? SoTrang { get; set; }
        public string? LoaiBia { get; set; }
        public DateTime? NgayPhatHanh { get; set; }
        public string? KichThuoc { get; set; }

        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5")]
        public byte? DanhGia { get; set; }
    }
}