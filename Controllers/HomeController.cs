using LinQinShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.IO; 
using System; 
using Microsoft.AspNetCore.Hosting;

namespace LinQinShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly LinQinShopContext _context;
        private readonly IWebHostEnvironment _env;

        public HomeController(LinQinShopContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var sp = await _context.SanPhams
                .OrderByDescending(s => s.MaSP)
                .ToListAsync();

            ViewBag.TotalProducts = await _context.SanPhams.CountAsync();
            return View(sp);
        }

        public IActionResult Error()
        {
            return View();
        }
        
    }
}