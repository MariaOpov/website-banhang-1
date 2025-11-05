using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class MauSac
{
    public int Id { get; set; }

    public string? MaMauSac { get; set; }

    public string TenMauSac { get; set; } = null!;

    public virtual ICollection<ChiTietSanPhamVpp> ChiTietSanPhamVpps { get; set; } = new List<ChiTietSanPhamVpp>();
}
