using LinQinShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LinQinShop.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly LinQinShopContext _context;

        public TaiKhoanController(LinQinShopContext context)
        {
            _context = context;
        }

        // Danh sách tài khoản (Admin mới xem được)
        public async Task<IActionResult> Index()
        {
            return View(await _context.TaiKhoans.ToListAsync());
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(m => m.MaTK == id);
            if (tk == null) return NotFound();

            return View(tk);
        }

        // Đăng ký
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(TaiKhoan tk, string confirmPassword)
        {
            if (tk.MatKhau != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp";
                return View(tk);
            }

            if (ModelState.IsValid)
            {
                // Kiểm tra tên đăng nhập đã tồn tại chưa
                var existingUser = await _context.TaiKhoans
                    .FirstOrDefaultAsync(x => x.TenDangNhap == tk.TenDangNhap);

                if (existingUser != null)
                {
                    ViewBag.Error = "Tên đăng nhập đã tồn tại";
                    return View(tk);
                }

                // mặc định user thường
                tk.VaiTro = "User";
                _context.Add(tk);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(tk);
        }
        public IActionResult CheckDB()
        {
            try
            {
                var canConnect = _context.Database.CanConnect();
                return Content(canConnect
                    ? "✓ DATABASE CONNECTED SUCCESSFULLY"
                    : "✗ DATABASE CONNECTION FAILED");
            }
            catch (Exception ex)
            {
                return Content("✗ DATABASE ERROR: " + ex.Message);
            }
        }

        // Đăng nhập
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string TenDangNhap, string MatKhau)
        {
            var tk = await _context.TaiKhoans
                .FirstOrDefaultAsync(x => x.TenDangNhap == TenDangNhap && x.MatKhau == MatKhau);

            if (tk != null)
            {
                HttpContext.Session.SetString("UserName", tk.TenDangNhap);
                HttpContext.Session.SetString("Role", tk.VaiTro);

                if (tk.VaiTro == "Admin")
                    return RedirectToAction("Index", "SanPham");
                else
                    return RedirectToAction("Index", "Home");
            }

            ViewBag.ThongBao = "Sai tên đăng nhập hoặc mật khẩu";
            return View();
        }

        // Đăng xuất
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Xóa (chỉ Admin)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(m => m.MaTK == id);
            if (tk == null) return NotFound();

            return View(tk);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tk = await _context.TaiKhoans.FindAsync(id);
            if (tk != null)
            {
                _context.TaiKhoans.Remove(tk);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
