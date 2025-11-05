using _FHS_Library_Management.Models; // Đảm bảo namespace đúng
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Cần để lấy thông tin sản phẩm
using System.Collections.Generic; // Cần cho List
using System.Linq; // Cần cho LINQ (Sum, FirstOrDefault)
using System.Threading.Tasks; // Cần cho async
using Microsoft.AspNetCore.Http; // Cần để truy cập Session
using System.Text.Json; // Cần để chuyển đổi đối tượng sang JSON

namespace _FHS_Library_Management.Controllers // Đảm bảo namespace đúng
{
    public class CartController : Controller
    {
        private readonly FHS_DB_LibraryManagementContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartController(FHS_DB_LibraryManagementContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // Key dùng để lưu giỏ hàng trong Session
        private const string CartSessionKey = "Cart";

        // GET: /Cart/Index (Hiển thị trang giỏ hàng)
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart); // Trả về View Views/Cart/Index.cshtml
        }

        // POST: /Cart/AddToCart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, string productType)
        {
            var cart = GetCart();
            CartItemViewModel? item = cart.FirstOrDefault(ci => ci.ProductId == productId && ci.ProductType == productType);

            if (item != null)
            {
                // Nếu sản phẩm đã có trong giỏ, tăng số lượng
                item.Quantity++;
            }
            else
            {
                // Nếu sản phẩm chưa có, lấy thông tin từ DB và thêm vào giỏ
                if (productType == "VPP")
                {
                    var sanPhamVpp = await _context.SanPhamVpps.FindAsync(productId);
                    if (sanPhamVpp != null)
                    {
                        cart.Add(new CartItemViewModel
                        {
                            ProductId = sanPhamVpp.Id,
                            ProductName = sanPhamVpp.TenSpvpp,
                            ProductImage = sanPhamVpp.HinhAnhSpvpp,
                            Price = sanPhamVpp.GiaSpvpp,
                            Quantity = 1,
                            ProductType = "VPP"
                        });
                    }
                }
                else if (productType == "Sach")
                {
                    var sach = await _context.Saches.FindAsync(productId);
                    if (sach != null)
                    {
                        cart.Add(new CartItemViewModel
                        {
                            ProductId = sach.Id,
                            ProductName = sach.TenSach,
                            ProductImage = sach.HinhAnh,
                            Price = sach.GiaBan,
                            Quantity = 1,
                            ProductType = "Sach"
                        });
                    }
                }
            }

            // Lưu giỏ hàng (đã cập nhật) trở lại Session
            SaveCart(cart);

            // Chuyển hướng về trang trước đó (hoặc trang chủ)
            // (Lưu ý: Nếu dùng AJAX, bạn sẽ trả về Json thay vì Redirect)
            return Redirect(Request.Headers["Referer"].ToString() ?? Url.Action("Index", "Home"));
        }

        
        private List<CartItemViewModel> GetCart()
        {
            var sessionData = _httpContextAccessor.HttpContext?.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(sessionData))
            {
                return new List<CartItemViewModel>(); 
            }
            try
            {
                return JsonSerializer.Deserialize<List<CartItemViewModel>>(sessionData) ?? new List<CartItemViewModel>();
            }
            catch
            {
                return new List<CartItemViewModel>(); 
            }
        }

        // Hàm lưu giỏ hàng vào Session
        private void SaveCart(List<CartItemViewModel> cart)
        {
            var sessionData = JsonSerializer.Serialize(cart);
            _httpContextAccessor.HttpContext?.Session.SetString(CartSessionKey, sessionData);
        }
    }
}