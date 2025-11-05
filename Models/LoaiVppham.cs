using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class LoaiVppham
{
    public int Id { get; set; }

    public string? IdloaiVpp { get; set; }

    public string TenLoaiVpp { get; set; } = null!;

    public int LoaiSanPhamId { get; set; }

    public virtual LoaiSanPham LoaiSanPham { get; set; } = null!;

    public virtual ICollection<SanPhamVpp> SanPhamVpps { get; set; } = new List<SanPhamVpp>();
}
