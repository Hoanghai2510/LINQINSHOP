using LinQinShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LinQinShop.Controllers
{
    public class DanhMucController : Controller
    {
        private readonly LinQinShopContext _context;

        public DanhMucController(LinQinShopContext context)
        {
            _context = context;
        }

        // GET: DanhMuc
        public async Task<IActionResult> Index()
        {
            return View(await _context.DanhMucs.ToListAsync());
        }

        // GET: DanhMuc/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var dm = await _context.DanhMucs.FirstOrDefaultAsync(m => m.MaDM == id);
            if (dm == null) return NotFound();

            return View(dm);
        }

        // GET: DanhMuc/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DanhMuc/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DanhMuc dm)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dm);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dm);
        }

        // GET: DanhMuc/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var dm = await _context.DanhMucs.FindAsync(id);
            if (dm == null) return NotFound();

            return View(dm);
        }

        // POST: DanhMuc/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DanhMuc dm)
        {
            if (id != dm.MaDM) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(dm);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dm);
        }

        // GET: DanhMuc/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var dm = await _context.DanhMucs.FirstOrDefaultAsync(m => m.MaDM == id);
            if (dm == null) return NotFound();

            return View(dm);
        }

        // POST: DanhMuc/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc != null)
            {
                _context.DanhMucs.Remove(danhMuc);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
