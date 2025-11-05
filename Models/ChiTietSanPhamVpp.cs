using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class ChiTietSanPhamVpp
{
    public int Idspvpp { get; set; }

    public byte? DanhGiaSpvpp { get; set; }

    public DateOnly? NgayDangSpvpp { get; set; }

    public int? SoLuongDaBanSpvpp { get; set; }

    public int? MauSacId { get; set; }

    public int? ChatLieuId { get; set; }

    public virtual ChatLieu? ChatLieu { get; set; }

    public virtual SanPhamVpp IdspvppNavigation { get; set; } = null!;

    public virtual MauSac? MauSac { get; set; }
}
