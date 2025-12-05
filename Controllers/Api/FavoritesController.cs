using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using TermProject.Data;
using TermProject.Models;

namespace TermProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoritesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public FavoritesController(ApplicationDbContext db) => _db = db;

        // POST: api/favorites/{snackId}
        [HttpPost("{snackId}")]
        [Authorize]
        public async Task<IActionResult> Add(int snackId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var snack = await _db.Snacks.FindAsync(snackId);
            if (snack == null) return NotFound(new { message = "Snack not found" });

            var exists = await _db.Favorites.FindAsync(userId, snackId);
            if (exists != null) return Conflict(new { message = "Already favorited" });

            var fav = new Favorite { ApplicationUserId = userId, SnackId = snackId };
            _db.Favorites.Add(fav);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Favorited", snackId });
        }

        // DELETE: api/favorites/{snackId}
        [HttpDelete("{snackId}")]
        [Authorize]
        public async Task<IActionResult> Remove(int snackId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var fav = await _db.Favorites.FindAsync(userId, snackId);
            if (fav == null) return NotFound(new { message = "Favorite not found" });

            _db.Favorites.Remove(fav);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/favorites
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> List()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var favorites = await _db.Favorites
                .Include(f => f.Snack)
                .Where(f => f.ApplicationUserId == userId)
                .Select(f => new { f.SnackId, f.Snack.Name, f.Snack.ImageUrl })
                .ToListAsync();
            return Ok(favorites);
        }
    }
}
