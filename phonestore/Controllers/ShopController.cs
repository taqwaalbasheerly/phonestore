using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phonestore.Data;

namespace phonestore.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Public catalog with search
        public async Task<IActionResult> Index(string? q)
        {
            var phones = from p in _context.Phones select p;

            if (!string.IsNullOrWhiteSpace(q))
                phones = phones.Where(p => p.Name.Contains(q) || p.Brand.Contains(q));

            return View(await phones.AsNoTracking().ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var phone = await _context.Phones.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (phone == null) return NotFound();

            return View(phone);
        }
    }
}
