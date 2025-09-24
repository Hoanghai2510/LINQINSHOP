using LinQinShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LinQinShop.Controllers
{
    public class HoaDonController : Controller
    {
        private readonly LinQinShopContext _context;

        public HoaDonController(LinQinShopContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.HoaDons
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHDs!)
                    .ThenInclude(ct => ct.SanPham)
                .ToListAsync();

            return View(list);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hd = await _context.HoaDons
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHDs!)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(m => m.MaHD == id);

            if (hd == null) return NotFound();

            return View(hd);
        }

        public IActionResult Create()
        {
            ViewBag.KhachHangs = _context.KhachHangs.ToList();
            ViewBag.NhanViens = _context.NhanViens.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HoaDon hd)
        {
            if (ModelState.IsValid)
            {
                hd.NgayLap = DateTime.Now;
                _context.Add(hd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(hd);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hd = await _context.HoaDons
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .FirstOrDefaultAsync(m => m.MaHD == id);

            if (hd == null) return NotFound();

            return View(hd);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hd = await _context.HoaDons.FindAsync(id);
            if (hd != null)
            {
                _context.HoaDons.Remove(hd);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}