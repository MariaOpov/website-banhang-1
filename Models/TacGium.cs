using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class TacGium
{
    public int Id { get; set; }

    public string? MaTacGia { get; set; }

    public string TenTacGia { get; set; } = null!;

    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
