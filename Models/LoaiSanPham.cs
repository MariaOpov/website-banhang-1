using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class LoaiSanPham
{
    public int Id { get; set; }

    public string? IdloaiSp { get; set; }

    public string TenLoaiSp { get; set; } = null!;

    public virtual ICollection<LoaiVppham> LoaiVpphams { get; set; } = new List<LoaiVppham>();
}
