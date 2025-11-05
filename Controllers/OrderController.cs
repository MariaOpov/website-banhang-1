using _FHS_Library_Management.Models; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using System.Collections.Generic; 
using System.Linq; 
using System.Threading.Tasks; 
using Microsoft.AspNetCore.Http; 
using System.Text.Json; 

namespace _FHS_Library_Management.Controllers 
{
    public class OrderController : Controller
    {
        private readonly FHS_DB_LibraryManagementContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrderController(FHS_DB_LibraryManagementContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // Key dùng để lưu giỏ hàng trong Session
        private const string CartSessionKey = "Cart";

        // GET: /Order/Checkout
        [HttpGet]
        public IActionResult Checkout()
        {
            var userIdString = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = GetCart();
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            // Tạo ViewModel tổng và gán giỏ hàng vào
            var viewModel = new CheckoutViewModel
            {
                CartItems = cart
            };

            return View(viewModel); 
        }

        // POST: /Order/Checkout 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel viewModel)
        {
            var userIdString = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int accountId))
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = GetCart();
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            if (ModelState.IsValid)
            {
                // 1. Tạo Hóa Đơn (Bảng HoaDon)
                var hoaDon = new HoaDon
                {
                    AccountId = accountId,
                    NgayDatHang = DateTime.Now,
                    TongTien = cart.Sum(item => item.TotalPrice),
                    TrangThai = "Chờ xử lý",

                    HoTenNguoiNhan = viewModel.OrderInfo.HoTenNguoiNhan,
                    DiaChiGiaoHang = viewModel.OrderInfo.DiaChiGiaoHang,
                    SoDienThoai = viewModel.OrderInfo.SoDienThoai
                };

                _context.HoaDons.Add(hoaDon);
                await _context.SaveChangesAsync();

                // 2. Tạo Chi Tiết Hóa Đơn
                foreach (var item in cart)
                {
                    var chiTiet = new ChiTietHoaDon
                    {
                        HoaDonId = hoaDon.Id,
                        SanPhamId = item.ProductId,
                        LoaiSanPham = item.ProductType,
                        SoLuong = item.Quantity,
                        DonGia = item.Price
                    };
                    _context.ChiTietHoaDons.Add(chiTiet);
                }

                await _context.SaveChangesAsync();

                // 3. Xóa giỏ hàng khỏi Session
                _httpContextAccessor.HttpContext?.Session.Remove(CartSessionKey);

                // 4. Chuyển đến trang "Đặt hàng thành công"
                return RedirectToAction("OrderConfirmation", new { id = hoaDon.Id });
            }

            viewModel.CartItems = cart;
            return View(viewModel); 
            // Trả về viewModel (kiểu CheckoutViewModel)
        }

        // Trang xác nhận đặt hàng thành công
        public async Task<IActionResult> OrderConfirmation(int id)
        {
            var hoaDon = await _context.HoaDons
                                    .Include(h => h.ChiTietHoaDons) 
                                    .FirstOrDefaultAsync(h => h.Id == id);

            if (hoaDon == null || hoaDon.AccountId.ToString() != _httpContextAccessor.HttpContext?.Session.GetString("UserId"))
            {
                return RedirectToAction("Index", "Home");
            }

            return View(hoaDon); 
            // Trả về Views/Order/OrderConfirmation.cshtml
        }


        private List<CartItemViewModel> GetCart()
        {
            var sessionData = _httpContextAccessor.HttpContext?.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(sessionData)) return new List<CartItemViewModel>();
            try
            {
                return JsonSerializer.Deserialize<List<CartItemViewModel>>(sessionData) ?? new List<CartItemViewModel>();
            }
            catch { return new List<CartItemViewModel>(); }
        }

    }
}