using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _FHS_Library_Management.Models;

namespace _FHS_Library_Management.Controllers
{
    public class LoaiVpphamsController : Controller
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public LoaiVpphamsController(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        // GET: LoaiVpphams
        public async Task<IActionResult> Index()
        {
            var fHS_DB_LibraryManagementContext = _context.LoaiVpphams.Include(l => l.LoaiSanPham);
            return View(await fHS_DB_LibraryManagementContext.ToListAsync());
        }

        // GET: LoaiVpphams/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiVppham = await _context.LoaiVpphams
                .Include(l => l.LoaiSanPham)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (loaiVppham == null)
            {
                return NotFound();
            }

            return View(loaiVppham);
        }

        // GET: LoaiVpphams/Create
        public IActionResult Create()
        {
            ViewData["LoaiSanPhamId"] = new SelectList(_context.LoaiSanPhams, "Id", "Id");
            return View();
        }

        // POST: LoaiVpphams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdloaiVpp,TenLoaiVpp,LoaiSanPhamId")] LoaiVppham loaiVppham)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loaiVppham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LoaiSanPhamId"] = new SelectList(_context.LoaiSanPhams, "Id", "Id", loaiVppham.LoaiSanPhamId);
            return View(loaiVppham);
        }

        // GET: LoaiVpphams/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiVppham = await _context.LoaiVpphams.FindAsync(id);
            if (loaiVppham == null)
            {
                return NotFound();
            }
            ViewData["LoaiSanPhamId"] = new SelectList(_context.LoaiSanPhams, "Id", "Id", loaiVppham.LoaiSanPhamId);
            return View(loaiVppham);
        }

        // POST: LoaiVpphams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdloaiVpp,TenLoaiVpp,LoaiSanPhamId")] LoaiVppham loaiVppham)
        {
            if (id != loaiVppham.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loaiVppham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoaiVpphamExists(loaiVppham.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LoaiSanPhamId"] = new SelectList(_context.LoaiSanPhams, "Id", "Id", loaiVppham.LoaiSanPhamId);
            return View(loaiVppham);
        }

        // GET: LoaiVpphams/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiVppham = await _context.LoaiVpphams
                .Include(l => l.LoaiSanPham)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (loaiVppham == null)
            {
                return NotFound();
            }

            return View(loaiVppham);
        }

        // POST: LoaiVpphams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loaiVppham = await _context.LoaiVpphams.FindAsync(id);
            if (loaiVppham != null)
            {
                _context.LoaiVpphams.Remove(loaiVppham);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LoaiVpphamExists(int id)
        {
            return _context.LoaiVpphams.Any(e => e.Id == id);
        }
    }
}
