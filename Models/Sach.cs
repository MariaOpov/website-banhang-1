using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class Sach
{
    public int Id { get; set; }

    public string? MaSach { get; set; }

    public string TenSach { get; set; } = null!;

    public decimal GiaBan { get; set; }

    public int TheLoaiId { get; set; }

    public int? TacGiaId { get; set; }

    public int? NhaXuatBanId { get; set; }

    public string? HinhAnh { get; set; }

    public string? MoTa { get; set; }

    public decimal? TrongLuong { get; set; }

    public virtual ChiTietSach? ChiTietSach { get; set; }

    public virtual NhaXuatBan? NhaXuatBan { get; set; }

    public virtual TacGium? TacGia { get; set; }

    public virtual TheLoaiSach TheLoai { get; set; } = null!;
}
