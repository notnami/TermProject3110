using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using TermProject.Data;

namespace TermProject.Controllers.Api
{
    [Route("api/snacks")]
    [ApiController]
    public class SnacksApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public SnacksApiController(ApplicationDbContext db) => _db = db;

        // GET: api/snacks?q=granola
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string q, [FromQuery] int[] excludeAllergens)
        {
            var snacks = _db.Snacks
                .Include(s => s.SnackAllergens).ThenInclude(sa => sa.Allergen)
                .AsQueryable();

            if (!string.IsNullOrEmpty(q)) snacks = snacks.Where(s => s.Name.Contains(q));
            if (excludeAllergens != null && excludeAllergens.Length > 0)
            {
                snacks = snacks.Where(s => !s.SnackAllergens.Any(sa => excludeAllergens.Contains(sa.AllergenId)));
            }

            var results = await snacks.Select(s => new {
                s.Id, s.Name, s.ImageUrl,
                Allergens = s.SnackAllergens.Select(sa => new { sa.AllergenId, Name = sa.Allergen != null ? sa.Allergen.Name : "" })
            }).ToListAsync();

            return Ok(results);
        }

        // GET: api/snacks/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var s = await _db.Snacks
                .Include(sn => sn.SnackAllergens).ThenInclude(sa => sa.Allergen)
                .FirstOrDefaultAsync(sn => sn.Id == id);
            if (s == null) return NotFound();
            return Ok(s);
        }

        // POST: api/snacks (authorized)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TermProject.Models.Snack snack)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Snacks.Add(snack);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = snack.Id }, snack);
        }

        // PUT: api/snacks/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TermProject.Models.Snack snack)
        {
            if (id != snack.Id) return BadRequest();
            _db.Entry(snack).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/snacks/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _db.Snacks.FindAsync(id);
            if (s == null) return NotFound();
            _db.Snacks.Remove(s);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
