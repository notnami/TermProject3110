using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TermProject.Data;
using TermProject.Models;
using System.Linq;
using System.Threading.Tasks;

namespace TermProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllergensApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AllergensApiController(ApplicationDbContext db) => _db = db;

        // GET: api/allergens
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _db.Allergens
                .Select(a => new { a.Id, a.Name })
                .ToListAsync();
            return Ok(list);
        }

        // GET: api/allergens/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var a = await _db.Allergens.FindAsync(id);
            if (a == null) return NotFound();
            return Ok(a);
        }

        // POST: api/allergens
        [HttpPost, Authorize]
        public async Task<IActionResult> Create([FromBody] Allergen allergen)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Allergens.Add(allergen);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = allergen.Id }, allergen);
        }

        // PUT: api/allergens/5
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Allergen allergen)
        {
            if (id != allergen.Id) return BadRequest();
            _db.Entry(allergen).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/allergens/5
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var a = await _db.Allergens.FindAsync(id);
            if (a == null) return NotFound();
            _db.Allergens.Remove(a);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
