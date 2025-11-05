using _FHS_Library_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace _FHS_Library_Management.ViewComponents
{
    [ViewComponent(Name = "VPPSubTypeMenu")]
    public class VPPSubTypeMenuComponents : ViewComponent
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public VPPSubTypeMenuComponents(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var danhSachLoaiVPP = await _context.LoaiVpphams.OrderBy(lsp => lsp.Id).ToListAsync();

            return View(danhSachLoaiVPP);
        }
    }
}