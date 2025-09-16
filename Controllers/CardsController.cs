using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A1_Gerry_Vilda.Data;
using PF_LAB3_BSIT31A1_Gerry_Vilda.Models;

namespace PF_LAB3_BSIT31A1_Gerry_Vilda.Controllers
{
    public class CardsController : Controller
    {
        private readonly GreedDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CardsController(GreedDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Cards
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var list = await _context.Cards.OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View(list);
        }

        // GET: Cards/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var card = await _context.Cards.FirstOrDefaultAsync(m => m.Id == id);
            if (card == null) return NotFound();
            return View(card);
        }

        // GET: Cards/Create
        public IActionResult Create() => View();

        // POST: Cards/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Rarity,Description")] Card card, IFormFile? Image)
        {
            if (ModelState.IsValid)
            {
                if (Image != null && Image.Length > 0)
                {
                    var folder = Path.Combine(_env.WebRootPath, "images", "cards");
                    Directory.CreateDirectory(folder);
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(Image.FileName)}";
                    var fullPath = Path.Combine(folder, fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await Image.CopyToAsync(stream);
                    }
                    card.ImagePath = $"/images/cards/{fileName}";
                }

                card.CreatedAt = DateTime.UtcNow;
                // optionally set CreatedById from user id
                _context.Add(card);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();
            return View(card);
        }

        // POST: Cards/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Rarity,Description,ImagePath")] Card card, IFormFile? Image)
        {
            if (id != card.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    if (Image != null && Image.Length > 0)
                    {
                        var folder = Path.Combine(_env.WebRootPath, "images", "cards");
                        Directory.CreateDirectory(folder);
                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(Image.FileName)}";
                        var fullPath = Path.Combine(folder, fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await Image.CopyToAsync(stream);
                        }
                        card.ImagePath = $"/images/cards/{fileName}";
                    }

                    _context.Update(card);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CardExists(card.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var card = await _context.Cards.FirstOrDefaultAsync(m => m.Id == id);
            if (card == null) return NotFound();
            return View(card);
        }

        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card != null)
            {
                _context.Cards.Remove(card);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CardExists(int id) => _context.Cards.Any(e => e.Id == id);
    }
}
