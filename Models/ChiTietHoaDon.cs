using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class ChiTietHoaDon
{
    public int Id { get; set; }

    public int HoaDonId { get; set; }

    public int SanPhamId { get; set; }

    public string LoaiSanPham { get; set; } = null!;

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public virtual HoaDon HoaDon { get; set; } = null!;
}
