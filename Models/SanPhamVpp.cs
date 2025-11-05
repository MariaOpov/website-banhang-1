using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class SanPhamVpp
{
    public int Id { get; set; }

    public string? Idspvpp { get; set; }

    public string TenSpvpp { get; set; } = null!;

    public decimal GiaSpvpp { get; set; }

    public int IdloaiVpp { get; set; }

    public int? ThuongHieuId { get; set; }

    public int? NhaSanXuatId { get; set; }

    public string? HinhAnhSpvpp { get; set; }

    public string? MoTaSpvpp { get; set; }

    public decimal? TrongLuongSpvpp { get; set; }

    public virtual ChiTietSanPhamVpp? ChiTietSanPhamVpp { get; set; }

    public virtual LoaiVppham IdloaiVppNavigation { get; set; } = null!;

    public virtual NhaSanXuat? NhaSanXuat { get; set; }

    public virtual ThuongHieu? ThuongHieu { get; set; }
}
