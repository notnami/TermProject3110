using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TermProject.Data;
using TermProject.Models;
using TermProject.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace TermProject.Controllers
{
    public class SnacksController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SnacksController(ApplicationDbContext db) => _db = db;

        // GET: Snacks
        public async Task<IActionResult> Index(string? search, int? allergenId)
        {
            var query = _db.Snacks
                .Include(s => s.SnackAllergens).ThenInclude(sa => sa.Allergen)
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(s => s.Name.Contains(search));

            // Filter out snacks containing allergen
            if (allergenId.HasValue)
                query = query.Where(s => !s.SnackAllergens.Any(sa => sa.AllergenId == allergenId));

            var vm = new SnackIndexViewModel
            {
                Snacks = await query.ToListAsync(),
                Allergens = await _db.Allergens.ToListAsync(),
                Search = search,
                AllergenId = allergenId
            };

            return View(vm);
        }

        // RESET filters — button on page links here
        public IActionResult ClearFilters()
        {
            return RedirectToAction(nameof(Index));
        }

        // GET: Snacks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var snack = await _db.Snacks
                .Include(s => s.SnackAllergens).ThenInclude(sa => sa.Allergen)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (snack == null) return NotFound();
            return View(snack);
        }

        // GET: Snacks/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewData["Allergens"] = _db.Allergens.ToList();
            return View();
        }

        // POST: Snacks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Name,ImageUrl,Ingredients")] Snack snack, int[] selectedAllergens)
        {
            if (ModelState.IsValid)
            {
                _db.Snacks.Add(snack);
                await _db.SaveChangesAsync();

                if (selectedAllergens != null)
                {
                    foreach (var a in selectedAllergens)
                        _db.SnackAllergens.Add(new SnackAllergen { SnackId = snack.Id, AllergenId = a });
                    await _db.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["Allergens"] = _db.Allergens.ToList();
            return View(snack);
        }

        // GET: Snacks/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var snack = await _db.Snacks
                .Include(s => s.SnackAllergens)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (snack == null) return NotFound();

            ViewData["Allergens"] = _db.Allergens.ToList();
            return View(snack);
        }

        // POST: Snacks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ImageUrl,Ingredients")] Snack snack, int[] selectedAllergens)
        {
            if (id != snack.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _db.Entry(snack).State = EntityState.Modified;

                // Delete old allergen links
                var existing = _db.SnackAllergens.Where(sa => sa.SnackId == id);
                _db.SnackAllergens.RemoveRange(existing);

                // Add new ones
                if (selectedAllergens != null)
                    foreach (var a in selectedAllergens)
                        _db.SnackAllergens.Add(new SnackAllergen { SnackId = id, AllergenId = a });

                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Allergens"] = _db.Allergens.ToList();
            return View(snack);
        }

        // GET: Snacks/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var snack = await _db.Snacks.FirstOrDefaultAsync(m => m.Id == id);
            if (snack == null) return NotFound();
            return View(snack);
        }

        // POST: Snacks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var snack = await _db.Snacks.FindAsync(id);
            if (snack == null) return NotFound();

            _db.Snacks.Remove(snack);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
