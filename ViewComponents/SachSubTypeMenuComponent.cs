using _FHS_Library_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace _FHS_Library_Management.ViewComponents
{
    [ViewComponent(Name = "SachSubTypeMenu")]

    public class SachSubTypeMenuComponent : ViewComponent
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public SachSubTypeMenuComponent(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Lấy danh sách Thể Loại Sách thay vì Loại VPP
            var danhSachTheLoai = await _context.TheLoaiSaches
                                                .OrderBy(tls => tls.Id)
                                                .ToListAsync();

            return View(danhSachTheLoai); // Trả về Default.cshtml
        }
    }
}