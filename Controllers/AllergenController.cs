using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TermProject.Data;
using TermProject.Models;
using System.Linq;
using System.Threading.Tasks;

namespace TermProject.Controllers
{
    public class AllergensController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AllergensController(ApplicationDbContext db) => _db = db;

        // GET: Allergens
        public async Task<IActionResult> Index()
        {
            return View(await _db.Allergens.ToListAsync());
        }

        // GET: Allergens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var allergen = await _db.Allergens.FirstOrDefaultAsync(a => a.Id == id);
            if (allergen == null) return NotFound();
            return View(allergen);
        }

        // GET: Allergens/Create
        [Authorize]
        public IActionResult Create() => View();

        // POST: Allergens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Name")] Allergen allergen)
        {
            if (ModelState.IsValid)
            {
                _db.Allergens.Add(allergen);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(allergen);
        }

        // GET: Allergens/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var allergen = await _db.Allergens.FindAsync(id);
            if (allergen == null) return NotFound();
            return View(allergen);
        }

        // POST: Allergens/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Allergen allergen)
        {
            if (id != allergen.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _db.Entry(allergen).State = EntityState.Modified;
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(allergen);
        }

        // GET: Allergens/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var allergen = await _db.Allergens.FirstOrDefaultAsync(a => a.Id == id);
            if (allergen == null) return NotFound();
            return View(allergen);
        }

        // POST: Allergens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var allergen = await _db.Allergens.FindAsync(id);
            if (allergen == null) return NotFound();
            _db.Allergens.Remove(allergen);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
