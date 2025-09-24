using LinQinShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LinQinShop.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly LinQinShopContext _context;

        public SanPhamController(LinQinShopContext context)
        {
            _context = context;
        }

        // Trang danh sách sản phẩm
        public async Task<IActionResult> Index()
        {
            var sp = await _context.SanPhams
                .Include(s => s.DanhMuc) // THÊM INCLUDE ĐỂ LẤY THÔNG TIN DANH MỤC
                .ToListAsync();
            return View(sp);
        }

        // Tìm kiếm sản phẩm
        [HttpGet]
        public async Task<IActionResult> Search(string keyword)
        {
            var query = _context.SanPhams
                .Include(s => s.DanhMuc) // THÊM INCLUDE
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(s => s.TenSP.Contains(keyword));
            }

            var result = await query.ToListAsync();
            return View("Index", result);
        }

        // Xem chi tiết sản phẩm
        public async Task<IActionResult> Details(int id)
        {
            var sp = await _context.SanPhams
                .Include(s => s.DanhMuc) // THÊM INCLUDE NẾU CẦN
                .FirstOrDefaultAsync(s => s.MaSP == id);

            if (sp == null) return NotFound();
            return View(sp);
        }
    }
}