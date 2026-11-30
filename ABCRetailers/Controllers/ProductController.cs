using ABCRetailers.Data;
using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace ABCRetailers.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;

        public ProductController(AppDbContext db)
        {
            _db = db;
        }

        private bool IsAdmin() =>
            HttpContext.Session.GetString("Role") == "Admin";

        // GET: /Product
        public async Task<IActionResult> Index()
        {
            var model = new ProductListViewModel
            {
                Products = await _db.Products.ToListAsync()
            };
            return View(model);
        }

        // GET: /Product/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        // GET: /Product/Create
        public IActionResult Create()
        {
            if (!IsAdmin())
                return Unauthorized();

            return View(new Product());
        }

        // POST: /Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!IsAdmin())
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(product);

            if (product.ProductId == Guid.Empty)
                product.ProductId = Guid.NewGuid();

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // GET: /Product/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            if (!IsAdmin())
                return Unauthorized();

            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: /Product/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Product product)
        {
            if (!IsAdmin())
                return Unauthorized();

            if (id != product.ProductId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(product);

            _db.Entry(product).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // GET: /Product/Delete/{id}
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!IsAdmin())
                return Unauthorized();

            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: /Product/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            if (!IsAdmin())
                return Unauthorized();

            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
