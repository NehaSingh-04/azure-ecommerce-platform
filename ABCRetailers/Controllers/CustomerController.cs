using ABCRetailers.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Controllers
{
    public class CustomerController : Controller
    {
        private readonly AppDbContext _db;

        public CustomerController(AppDbContext db)
        {
            _db = db;
        }

        private Guid? CurrentUserId
        {
            get
            {
                var s = HttpContext.Session.GetString("UserId");
                return Guid.TryParse(s, out var id) ? id : (Guid?)null;
            }
        }

        public IActionResult Dashboard()
        {
            if (CurrentUserId == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        public async Task<IActionResult> Orders()
        {
            if (CurrentUserId == null)
                return RedirectToAction("Login", "Account");

            var orders = await _db.Orders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .Where(o => o.UserId == CurrentUserId.Value)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}
