using _FHS_Library_Management.Models; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using System.Linq; 
using System.Threading.Tasks;

// dùng cho excel
using OfficeOpenXml; 
using System.IO;
using ClosedXML.Excel; 

namespace _FHS_Library_Management.Controllers
{
    public class AdminController : Controller
    {
        // 1. Khai báo và nhận DbContext
        private readonly FHS_DB_LibraryManagementContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminController(FHS_DB_LibraryManagementContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // Action Index (trang chính của Admin) - Hiển thị danh sách đơn hàng
        public async Task<IActionResult> Index()
        {
            // 2. Bảo vệ: Kiểm tra quyền Admin
            if (_httpContextAccessor.HttpContext?.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Index", "Home"); 
            }

            // 3. Lấy tất cả Hóa đơn, sắp xếp mới nhất lên đầu
            // Dùng Include() để JOIN bảng Accounts và lấy Tên/Email người dùng
            var danhSachHoaDon = await _context.HoaDons
                .Include(h => h.Account) 
                .OrderByDescending(h => h.NgayDatHang) 
                .ToListAsync();

            // 4. Gửi danh sách Hóa đơn đến View
            return View(danhSachHoaDon);
        }

        // POST: /Admin/ApproveOrder/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveOrder(int id)
        {
            // 1. Bảo vệ: Kiểm tra quyền Admin
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            // 2. Tìm đơn hàng
            var hoaDon = await _context.HoaDons.FindAsync(id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            // 3. Cập nhật trạng thái
            hoaDon.TrangThai = "Đã duyệt"; 

            try
            {
                _context.Update(hoaDon); 
                await _context.SaveChangesAsync(); 
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "Lỗi khi duyệt đơn hàng.";
            }

            // 4. Quay lại trang danh sách đơn hàng
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/RejectOrder/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectOrder(int id)
        {
            // 1. Bảo vệ: Kiểm tra quyền Admin
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            // 2. Tìm đơn hàng
            var hoaDon = await _context.HoaDons.FindAsync(id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            // 3. Cập nhật trạng thái
            hoaDon.TrangThai = "Đã hủy"; // Đặt trạng thái là Đã hủy

            try
            {
                _context.Update(hoaDon);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "Lỗi khi hủy đơn hàng.";
            }

            // 4. Quay lại trang danh sách đơn hàng
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            // 1. Bảo vệ: Kiểm tra quyền Admin
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            // 2. Lấy đơn hàng và các thông tin liên quan
            var hoaDon = await _context.HoaDons
                .Include(h => h.Account) // JOIN bảng Account
                .Include(h => h.ChiTietHoaDons) // JOIN bảng ChiTietHoaDon
                .FirstOrDefaultAsync(h => h.Id == id); // Tìm theo ID

            if (hoaDon == null)
            {
                return NotFound();
            }

            // 3. (Sẽ làm ở bước sau) Lấy tên sản phẩm cho từng ChiTietHoaDon
            // Hiện tại, chúng ta chỉ gửi đối tượng hoaDon đến View
            // View sẽ phải tự xử lý việc hiển thị tên sản phẩm (hơi phức tạp)
            // Hoặc chúng ta sẽ tạo ViewModel sau

            // 4. Gửi Hóa đơn đến View
            return View(hoaDon); // Trả về Views/Admin/Details.cshtml
        }

        // GET: /Admin/ExportToExcel
        public async Task<IActionResult> ExportToExcel()
        {
            // 1. Bảo vệ: Kiểm tra quyền Admin
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            // 2. Lấy dữ liệu cần xuất (ví dụ: các đơn hàng "Đã duyệt")
            var donHangDaDuyet = await _context.HoaDons
                .Where(h => h.TrangThai == "Đã duyệt")
                .Include(h => h.Account)
                .OrderByDescending(h => h.NgayDatHang)
                .ToListAsync();

            // 3. Tạo file Excel bằng ClosedXML
            using (var workbook = new XLWorkbook())
            {
                // Tạo một sheet mới
                var worksheet = workbook.Worksheets.Add("DonHangDaDuyet");
                var currentRow = 1; // Bắt đầu từ hàng 1

                // 4. Thêm Tiêu đề (Header) cho cột
                worksheet.Cell(currentRow, 1).Value = "Mã ĐH";
                worksheet.Cell(currentRow, 2).Value = "Người đặt (Email)";
                worksheet.Cell(currentRow, 3).Value = "Ngày đặt";
                worksheet.Cell(currentRow, 4).Value = "Trạng thái";
                worksheet.Cell(currentRow, 5).Value = "Tổng tiền";

                // (Tùy chỉnh: Làm đậm hàng tiêu đề)
                worksheet.Row(currentRow).Style.Font.Bold = true;

                // 5. Thêm Dữ liệu (Data)
                foreach (var donHang in donHangDaDuyet)
                {
                    currentRow++; // Sang hàng tiếp theo
                    worksheet.Cell(currentRow, 1).Value = donHang.Id;
                    worksheet.Cell(currentRow, 2).Value = donHang.Account?.Gmail;
                    worksheet.Cell(currentRow, 3).Value = donHang.NgayDatHang;
                    worksheet.Cell(currentRow, 4).Value = donHang.TrangThai;
                    worksheet.Cell(currentRow, 5).Value = donHang.TongTien;

                    // (Định dạng ô Ngày đặt và Tổng tiền)
                    worksheet.Cell(currentRow, 3).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0 VNĐ";
                }

                // (Tùy chọn: Tự động điều chỉnh độ rộng cột)
                worksheet.Columns().AdjustToContents();

                // 6. Lưu file vào bộ nhớ và Trả về cho người dùng
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream); // Lưu workbook vào stream
                    var content = stream.ToArray(); // Chuyển stream thành mảng byte

                    string excelName = $"BaoCaoDonHang_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";

                    // Trả về file Excel
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
                }
            }
        }

    }
}