using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phonestore.Data;
using phonestore.Models;
using phonestore.Services;

namespace phonestore.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CartService _cart;
        private readonly UserManager<IdentityUser> _userManager;

        public CartController(ApplicationDbContext context, CartService cart, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _cart = cart;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var items = _cart.GetCart();
            ViewBag.Total = items.Sum(i => i.LineTotal);
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id, int qty = 1)
        {
            if (qty < 1) qty = 1;

            var phone = await _context.Phones.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (phone == null) return NotFound();

            var cart = _cart.GetCart();
            var existing = cart.FirstOrDefault(x => x.PhoneId == id);
            if (existing == null)
            {
                cart.Add(new CartItem
                {
                    PhoneId = phone.Id,
                    Name = phone.Name,
                    Brand = phone.Brand,
                    Price = phone.Price,
                    Quantity = qty
                });
            }
            else
            {
                existing.Quantity += qty;
            }

            _cart.SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = _cart.GetCart();
            cart.RemoveAll(x => x.PhoneId == id);
            _cart.SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout()
        {
            var cart = _cart.GetCart();
            if (cart.Count == 0) return RedirectToAction(nameof(Index));

            // Validate stock
            var phoneIds = cart.Select(c => c.PhoneId).ToList();
            var phones = await _context.Phones.Where(p => phoneIds.Contains(p.Id)).ToListAsync();

            foreach (var item in cart)
            {
                var p = phones.FirstOrDefault(x => x.Id == item.PhoneId);
                if (p == null) return RedirectToAction(nameof(Index));

                if (item.Quantity > p.Stock)
                {
                    TempData["Error"] = $"Not enough stock for {p.Name}. Available: {p.Stock}.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var order = new Order
            {
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                TotalAmount = cart.Sum(i => i.LineTotal),
                Items = cart.Select(i => new OrderItem
                {
                    PhoneId = i.PhoneId,
                    Quantity = i.Quantity,
                    UnitPrice = i.Price
                }).ToList()
            };

            _context.Orders.Add(order);

            // Reduce stock
            foreach (var item in cart)
            {
                var p = phones.First(x => x.Id == item.PhoneId);
                p.Stock -= item.Quantity;
                _context.Phones.Update(p);
            }

            await _context.SaveChangesAsync();
            _cart.Clear();

            return RedirectToAction(nameof(Success), new { id = order.Id });
        }

        [Authorize]
        public async Task<IActionResult> Success(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Phone)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            // Only owner or admin can view
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && user != null && order.UserId != user.Id)
                return Forbid();

            return View(order);
        }
    }
}
