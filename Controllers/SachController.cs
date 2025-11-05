using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Tasks;
using _FHS_Library_Management.Models;
using System.Linq;

namespace _FHS_Library_Management.Controllers
{
    public class SachController : Controller
    {
        // 1. Khai báo và nhận DbContext
        private readonly FHS_DB_LibraryManagementContext _context;

        public SachController(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        // 2. Action Index (hiện danh sách Sách, có lọc theo Thể loại)
        public async Task<IActionResult> Index(int? id) // id ở đây là ID của TheLoaiSach
        {
            // Bắt đầu truy vấn bảng 'Saches'
            var query = _context.Saches
                .Include(s => s.TheLoai)     // JOIN TheLoaiSach
                .Include(s => s.TacGia)      // JOIN TacGia
                .Include(s => s.NhaXuatBan)  // JOIN NhaXuatBan
                .Include(s => s.ChiTietSach) // JOIN ChiTiet_Sach
                .AsQueryable();

            // Logic lọc theo Thể loại Sách ID
            if (id.HasValue && id > 0)
            {
                query = query.Where(s => s.TheLoaiId == id);
            }

            // Sắp xếp và thực thi truy vấn
            var danhSachSach = await query.OrderBy(s => s.Id).ToListAsync();

            // Trả về View Index (Views/Sach/Index.cshtml) với danh sách Sách
            return View(danhSachSach);
        }

        // 3. Action Details (Chi tiết của một cuốn Sách)
        // Tìm theo ID
        // GET: Sach/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) { return NotFound(); }

            // Tìm một cuốn sách theo ID và lấy tất cả thông tin liên quan
            var sach = await _context.Saches
                .Include(s => s.TheLoai)
                .Include(s => s.TacGia)
                .Include(s => s.NhaXuatBan)
                .Include(s => s.ChiTietSach)
                .FirstOrDefaultAsync(m => m.Id == id); // WHERE Id == id

            if (sach == null) { return NotFound(); }

            return View(sach);
        }
    }
}