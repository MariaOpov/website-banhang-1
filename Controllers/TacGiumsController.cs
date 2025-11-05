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
    public class TacGiumsController : Controller
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public TacGiumsController(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        // GET: TacGiums
        public async Task<IActionResult> Index()
        {
            return View(await _context.TacGia.ToListAsync());
        }

        // GET: TacGiums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tacGium = await _context.TacGia
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tacGium == null)
            {
                return NotFound();
            }

            return View(tacGium);
        }

        // GET: TacGiums/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TacGiums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaTacGia,TenTacGia")] TacGium tacGium)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tacGium);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tacGium);
        }

        // GET: TacGiums/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tacGium = await _context.TacGia.FindAsync(id);
            if (tacGium == null)
            {
                return NotFound();
            }
            return View(tacGium);
        }

        // POST: TacGiums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MaTacGia,TenTacGia")] TacGium tacGium)
        {
            if (id != tacGium.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tacGium);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TacGiumExists(tacGium.Id))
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
            return View(tacGium);
        }

        // GET: TacGiums/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tacGium = await _context.TacGia
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tacGium == null)
            {
                return NotFound();
            }

            return View(tacGium);
        }

        // POST: TacGiums/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tacGium = await _context.TacGia.FindAsync(id);
            if (tacGium != null)
            {
                _context.TacGia.Remove(tacGium);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TacGiumExists(int id)
        {
            return _context.TacGia.Any(e => e.Id == id);
        }
    }
}
