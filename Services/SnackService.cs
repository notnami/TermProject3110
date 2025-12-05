using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TermProject.Data;
using TermProject.Models;

namespace TermProject.Services
{   public class SnackService
    {
        private readonly ApplicationDbContext _db;
        public SnackService(ApplicationDbContext db) => _db = db;

        
        /// returns true if the snack contains allergen
        public async Task<bool> SnackContainsAllergen(int snackId, int allergenId)
        {
            return await _db.SnackAllergens
                .AnyAsync(sa => sa.SnackId == snackId && sa.AllergenId == allergenId);
        }

    
        /// returns a snack with its allergens 
       
        public async Task<Snack?> GetSnackWithAllergensAsync(int snackId)
        {
            return await _db.Snacks
                .Include(s => s.SnackAllergens)
                    .ThenInclude(sa => sa.Allergen)
                .FirstOrDefaultAsync(s => s.Id == snackId);
        }


        /// search snacks by name and exclude snacks that contain any given allergen ids
        public async Task<List<Snack>> SearchSnacksAsync(string? query, int[]? excludeAllergenIds)
        {
            var snacks = _db.Snacks
                .Include(s => s.SnackAllergens).ThenInclude(sa => sa.Allergen)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
                snacks = snacks.Where(s => s.Name.Contains(query));

            if (excludeAllergenIds != null && excludeAllergenIds.Length > 0)
            {
                snacks = snacks.Where(s => !s.SnackAllergens.Any(sa => excludeAllergenIds.Contains(sa.AllergenId)));
            }

            return await snacks.ToListAsync();
        }

    
        /// returns favorite snack ids for a given user 
        public async Task<List<int>> GetFavoriteSnackIdsForUserAsync(string userId)
        {
            return await _db.Favorites
                .Where(f => f.ApplicationUserId == userId)
                .Select(f => f.SnackId)
                .ToListAsync();
        }

      
        /// turns snacks with a flag indicating if they are favorited by the user
        /// make UI to show a star/favorite state per snack
        
        public async Task<List<(Snack Snack, bool IsFavorite)>> GetSnacksWithFavoriteFlagAsync(string? userId, string? query, int[]? excludeAllergenIds)
        {
            var snacks = await SearchSnacksAsync(query, excludeAllergenIds);
            var favoriteIds = new HashSet<int>();
            if (!string.IsNullOrEmpty(userId))
            {
                var favs = await GetFavoriteSnackIdsForUserAsync(userId);
                favoriteIds = new HashSet<int>(favs);
            }

            return snacks.Select(s => (s, favoriteIds.Contains(s.Id))).ToList();
        }
    }
}
