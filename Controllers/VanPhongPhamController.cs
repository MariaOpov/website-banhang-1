using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Tasks;
using _FHS_Library_Management.Models; 
using System.Linq; 

namespace _FHS_Library_Management.Controllers
{
    public class VanPhongPhamController : Controller
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public VanPhongPhamController(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        // Action Index hiện danh sách VPP, có lọc theo LoaiVPPham
        public async Task<IActionResult> Index(int? id) 
        {
            // Bắt đầu truy vấn SanPhamVpps
            var query = _context.SanPhamVpps
                .Include(sp => sp.IdloaiVppNavigation) 
                .Include(sp => sp.ThuongHieu)          
                .Include(sp => sp.NhaSanXuat)          
                .Include(sp => sp.ChiTietSanPhamVpp)   
                    .ThenInclude(ct => ct.MauSac)    
                .Include(sp => sp.ChiTietSanPhamVpp)
                    .ThenInclude(ct => ct.ChatLieu)    
                .AsQueryable(); 

            // Logic lọc theo LoaiVPPham ID
            if (id.HasValue && id > 0)
            {
                query = query.Where(sp => sp.IdloaiVpp == id);
            }

            // Sắp xếp và thực thi truy vấn
            var danhSachVPP = await query.OrderBy(sp => sp.Id).ToListAsync();

            // Trả về View Index (Views/VanPhongPham/Index.cshtml) với danh sách VPP
            return View(danhSachVPP);
        }

        // Chi tiết của một sản phẩm (Văn phòng phẩm)
        // Tìm theo ID
        // GET: LoaiVpphams/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) { return NotFound(); }

            var sanPham = await _context.SanPhamVpps
                .Include(sp => sp.IdloaiVppNavigation)
                .Include(sp => sp.ThuongHieu)
                .Include(sp => sp.NhaSanXuat)
                .Include(sp => sp.ChiTietSanPhamVpp)
                    .ThenInclude(ct => ct.MauSac)
                .Include(sp => sp.ChiTietSanPhamVpp)
                    .ThenInclude(ct => ct.ChatLieu)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sanPham == null) { return NotFound(); }
            return View(sanPham);
        }



        
    }
}