namespace _FHS_Library_Management.Models // Đảm bảo namespace đúng
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Price * Quantity;

        // Thêm thuộc tính này để phân biệt Sách và VPP
        public string ProductType { get; set; } = string.Empty; // Ví dụ: "VPP" hoặc "Sach"
    }
}