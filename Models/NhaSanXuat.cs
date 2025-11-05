using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class NhaSanXuat
{
    public int Id { get; set; }

    public string? MaNsx { get; set; }

    public string TenNsx { get; set; } = null!;

    public virtual ICollection<SanPhamVpp> SanPhamVpps { get; set; } = new List<SanPhamVpp>();
}
