using System;
using System.Linq;
using System.Threading.Tasks;
using ABCRetailers.Data;
using ABCRetailers.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace ABCRetailers.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _db;

        public CartController(AppDbContext db)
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

        private async Task<Cart> GetOrCreateCart()
        {
            var userId = CurrentUserId;
            if (userId == null)
                throw new Exception("NOT_LOGGED_IN");

            var cart = await _db.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId.Value);

            if (cart == null)
            {
                cart = new Cart
                {
                    CartId = Guid.NewGuid(),
                    UserId = userId.Value,
                    Items = new System.Collections.Generic.List<CartItem>()
                };

                _db.Carts.Add(cart);
                await _db.SaveChangesAsync();
            }

            return cart;
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            try
            {
                var cart = await GetOrCreateCart();
                return View(cart);
            }
            catch (Exception ex) when (ex.Message == "NOT_LOGGED_IN")
            {
                return RedirectToAction("Login", "Account");
            }
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Guid productId, int quantity = 1)
        {
            try
            {
                var cart = await GetOrCreateCart();

                // reload to ensure latest state
                cart = await _db.Carts
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.CartId == cart.CartId);

                var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
                if (product == null)
                    return NotFound();

                var existing = cart.Items.FirstOrDefault(i => i.ProductId == productId);

                if (existing == null)
                {
                    var newItem = new CartItem
                    {
                        CartItemId = Guid.NewGuid(),
                        CartId = cart.CartId,
                        ProductId = product.ProductId,
                        Quantity = quantity,
                        UnitPrice = product.Price
                    };

                    _db.CartItems.Add(newItem);
                }
                else
                {
                    existing.Quantity += quantity;
                    _db.CartItems.Update(existing);
                }

                try
                {
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // ignore concurrency glitches – user will see updated cart on next request
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex) when (ex.Message == "NOT_LOGGED_IN")
            {
                return RedirectToAction("Login", "Account");
            }
        }

        // POST: /Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid cartItemId, int quantity)
        {
            try
            {
                var cart = await GetOrCreateCart();

                var item = cart.Items.FirstOrDefault(i => i.CartItemId == cartItemId);
                if (item == null)
                    return NotFound();

                if (quantity <= 0)
                {
                    _db.CartItems.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                    _db.CartItems.Update(item);
                }

                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            catch (Exception ex) when (ex.Message == "NOT_LOGGED_IN")
            {
                return RedirectToAction("Login", "Account");
            }
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(Guid cartItemId)
        {
            try
            {
                var cart = await GetOrCreateCart();

                var item = cart.Items.FirstOrDefault(i => i.CartItemId == cartItemId);
                if (item == null)
                    return NotFound();

                _db.CartItems.Remove(item);
                await _db.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            catch (Exception ex) when (ex.Message == "NOT_LOGGED_IN")
            {
                return RedirectToAction("Login", "Account");
            }
        }

        // GET: /Cart/Checkout
        public async Task<IActionResult> Checkout()
        {
            try
            {
                var cart = await GetOrCreateCart();
                if (!cart.Items.Any())
                    return RedirectToAction("Index");

                return View(cart);   // Views/Cart/Checkout.cshtml
            }
            catch (Exception ex) when (ex.Message == "NOT_LOGGED_IN")
            {
                return RedirectToAction("Login", "Account");
            }
        }

        // POST: /Cart/ConfirmCheckout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmCheckout()
        {
            try
            {
                var userId = CurrentUserId;
                if (userId == null)
                    return RedirectToAction("Login", "Account");

                var cart = await _db.Carts
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.UserId == userId.Value);

                if (cart == null || !cart.Items.Any())
                    return RedirectToAction("Index");

                var order = new Order
                {
                    OrderId = Guid.NewGuid(),
                    UserId = userId.Value,
                    OrderDate = DateTime.UtcNow,
                    Status = "Pending",
                    Items = cart.Items.Select(i => new OrderItem
                    {
                        OrderItemId = Guid.NewGuid(),
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    }).ToList()
                };

                _db.Orders.Add(order);

                _db.CartItems.RemoveRange(cart.Items);
                _db.Carts.Remove(cart);

                await _db.SaveChangesAsync();

                return RedirectToAction("Success");
            }
            catch (Exception ex) when (ex.Message == "NOT_LOGGED_IN")
            {
                return RedirectToAction("Login", "Account");
            }
        }

        // GET: /Cart/Success
        public IActionResult Success()
        {
            return View();  // Views/Cart/Success.cshtml
        }
    }
}
