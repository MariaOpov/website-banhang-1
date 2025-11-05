using System;
using System.Collections.Generic;

namespace _FHS_Library_Management.Models;

public partial class ChatLieu
{
    public int Id { get; set; }

    public string? MaChatLieu { get; set; }

    public string TenChatLieu { get; set; } = null!;

    public virtual ICollection<ChiTietSanPhamVpp> ChiTietSanPhamVpps { get; set; } = new List<ChiTietSanPhamVpp>();
}
