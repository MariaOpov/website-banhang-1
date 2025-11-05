using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class NhaXuatBan
{
    public int Id { get; set; }

    public string? MaNxb { get; set; }

    public string TenNxb { get; set; } = null!;

    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
