using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class ChiTietSach
{
    public int SachId { get; set; }

    public int? SoTrang { get; set; }

    public string? LoaiBia { get; set; }

    public DateOnly? NgayPhatHanh { get; set; }

    public string? KichThuoc { get; set; }

    public byte? DanhGia { get; set; }

    public int? SoLuongDaBan { get; set; }

    public virtual Sach Sach { get; set; } = null!;
}
