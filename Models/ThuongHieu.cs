using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class ThuongHieu
{
    public int Id { get; set; }

    public string? MaThuongHieu { get; set; }

    public string TenThuongHieu { get; set; } = null!;

    public virtual ICollection<SanPhamVpp> SanPhamVpps { get; set; } = new List<SanPhamVpp>();
}
