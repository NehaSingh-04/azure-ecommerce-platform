using System;
using System.Linq;
using System.Threading.Tasks;
using ABCRetailers.Data;
using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace ABCRetailers.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _db;

        public OrderController(AppDbContext db)
        {
            _db = db;
        }

        private string? Role => HttpContext.Session.GetString("Role");

        private Guid? CurrentUserId
        {
            get
            {
                var s = HttpContext.Session.GetString("UserId");
                return Guid.TryParse(s, out var id) ? id : (Guid?)null;
            }
        }

        private bool IsAdmin() => Role == "Admin";

        // REDIRECT /Order/Dashboard → /Admin/Index
        public IActionResult Dashboard()
        {
            return RedirectToAction("Index", "Admin");
        }

        // ADMIN: List Orders
        public async Task<IActionResult> Index(string? status, string? filter)
        {
            if (!IsAdmin())
                return Unauthorized();

            var query = _db.Orders.Include(o => o.Items).AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(o => o.Status == status);

            if (filter == "today")
            {
                var today = DateTime.UtcNow.Date;
                query = query.Where(o => o.OrderDate.Date == today);
            }

            return View(await query.OrderByDescending(o => o.OrderDate).ToListAsync());
        }

        // CUSTOMER: My orders
        public async Task<IActionResult> MyOrders()
        {
            var userId = CurrentUserId;
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var orders = await _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId.Value)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // ORDER DETAILS
        public async Task<IActionResult> Details(Guid id)
        {
            var order = await _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            var uid = CurrentUserId;

            if (!IsAdmin() && (uid == null || order.UserId != uid.Value))
                return Unauthorized();

            return View(order);
        }

        // UPDATE ORDER STATUS (ADMIN)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(Guid id, string status)
        {
            if (!IsAdmin())
                return Unauthorized();

            var order = await _db.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.Status = status;
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
