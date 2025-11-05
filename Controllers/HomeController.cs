using _FHS_Library_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks; 

namespace _FHS_Library_Management.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly FHS_DB_LibraryManagementContext _context; 


        public HomeController(ILogger<HomeController> logger, FHS_DB_LibraryManagementContext context)
        {
            _logger = logger;
            _context = context; 
        }

        public IActionResult Index()
        {
            return View();
        }

        // test
        public IActionResult Hello()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // GET: /Home/Search?keyword=...
        public async Task<IActionResult> Search(string keyword)
        {
            ViewBag.Keyword = keyword;
            var results = new List<object>();

            if (!string.IsNullOrEmpty(keyword))
            {
                // 1. Tìm VPP
                var vppResults = await _context.SanPhamVpps
                    .Include(s => s.IdloaiVppNavigation)
                    .Where(p => p.TenSpvpp.Contains(keyword))
                    .ToListAsync();
                results.AddRange(vppResults);

                // 2. Tìm Sách
                var sachResults = await _context.Saches
                    .Include(s => s.TacGia)
                    .Where(s => s.TenSach.Contains(keyword))
                    .ToListAsync();
                results.AddRange(sachResults);
            }

            return View(results); 
        }

        // admin management
        public IActionResult AdminManagement()
        {
            return PartialView();
        }

        public IActionResult QuanLyKhac()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}