using ABCRetailers.Data;
using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace ABCRetailers.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        private string? Role => HttpContext.Session.GetString("Role");
        private bool IsAdmin() => Role == "Admin";

        // ========================
        // DASHBOARD
        // ========================
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return Unauthorized();

            var orders = await _db.Orders.Include(o => o.Items).ToListAsync();
            var today = DateTime.UtcNow.Date;

            var vm = new DashboardViewModel
            {
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(o => o.Status == "Pending"),
                ProcessingOrders = orders.Count(o => o.Status == "Processing"),
                CompletedOrders = orders.Count(o => o.Status == "Completed"),
                CancelledOrders = orders.Count(o => o.Status == "Cancelled"),
                TodaysOrders = orders.Count(o => o.OrderDate.Date == today),
                TotalRevenue = orders.Sum(o => o.Total)
            };

            return View(vm);
        }

        // ========================
        // MANAGE PRODUCTS
        // ========================
        public async Task<IActionResult> Products()
        {
            if (!IsAdmin())
                return Unauthorized();

            var products = await _db.Products.ToListAsync();
            return View(products);
        }

        // ADD PRODUCT
        [HttpGet]
        public IActionResult AddProduct()
        {
            if (!IsAdmin())
                return Unauthorized();

            return View(new Product());
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product model)
        {
            if (!IsAdmin())
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(model);

            model.ProductId = Guid.NewGuid();
            _db.Products.Add(model);
            await _db.SaveChangesAsync();

            return RedirectToAction("Products");
        }

        // EDIT PRODUCT
        [HttpGet]
        public async Task<IActionResult> EditProduct(Guid id)
        {
            if (!IsAdmin())
                return Unauthorized();

            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(Product model)
        {
            if (!IsAdmin())
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(model);

            var existing = await _db.Products.FindAsync(model.ProductId);
            if (existing == null)
                return NotFound();

            existing.ProductName = model.ProductName;
            existing.Description = model.Description;
            existing.Price = model.Price;
            existing.StockAvailable = model.StockAvailable;
            existing.ImageUrl = model.ImageUrl;

            await _db.SaveChangesAsync();

            return RedirectToAction("Products");
        }

        // DELETE PRODUCT (FINAL WORKING VERSION — NO ROUTE OVERRIDE)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            if (!IsAdmin())
                return Unauthorized();

            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return RedirectToAction("Products");
        }

        // USERS LIST
        public async Task<IActionResult> Users()
        {
            if (!IsAdmin())
                return Unauthorized();

            var users = await _db.Users.OrderBy(u => u.Username).ToListAsync();
            return View(users);
        }

        // ORDERS PAGE (REDIRECTS)
        public IActionResult Orders()
        {
            if (!IsAdmin())
                return Unauthorized();

            return RedirectToAction("Index", "Order");
        }

        // REVENUE PAGE
        public async Task<IActionResult> Revenue()
        {
            if (!IsAdmin())
                return Unauthorized();

            var orders = await _db.Orders.ToListAsync();
            ViewBag.TotalRevenue = orders.Sum(o => o.Total);

            return View();
        }

        // LOW STOCK ALERT PAGE
        public async Task<IActionResult> LowStock()
        {
            if (!IsAdmin())
                return Unauthorized();

            var lowStock = await _db.Products
                .Where(p => p.StockAvailable < 10)
                .ToListAsync();

            return View(lowStock);
        }
    }
}
