using _FHS_Library_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq; 
using System.Threading.Tasks; 

namespace _FHS_Library_Management.ViewComponents
{
    [ViewComponent(Name = "TypeMenu")]
    public class TypeMenuComponents : ViewComponent
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public TypeMenuComponents(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var danhSachLoaiSP = await _context.LoaiSanPhams.OrderBy(lsp => lsp.Id).ToListAsync();

            return View(danhSachLoaiSP);
        }
    }
}