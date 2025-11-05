using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class TheLoaiSach
{
    public int Id { get; set; }

    public string? MaTheLoai { get; set; }

    public string TenTheLoai { get; set; } = null!;

    public int LoaiSanPhamId { get; set; }

    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
