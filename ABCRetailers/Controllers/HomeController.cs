using ABCRetailers.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            // Get 6 random products for Featured section
            var featured = await _db.Products
                .OrderBy(x => Guid.NewGuid())
                .Take(6)
                .ToListAsync();

            ViewBag.FeaturedProducts = featured;

            return View();
        }

        // -----------------------------
        // PRIVACY PAGE (REQUIRED)
        // -----------------------------
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
