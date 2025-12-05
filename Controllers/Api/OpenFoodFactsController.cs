// Controllers/Api/OpenFoodFactsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using TermProject.Services;
using TermProject.Data;
using TermProject.Models;

namespace TermProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpenFoodFactsController : ControllerBase
    {
        private readonly OpenFoodFactsService _off;
        private readonly ApplicationDbContext _db;

        public OpenFoodFactsController(OpenFoodFactsService off, ApplicationDbContext db)
        {
            _off = off;
            _db = db;
        }

        /// <summary>
        /// Search OFF and return simplified product objects for UI consumption.
        /// GET /api/openfoodfacts/search?q=granola
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { message = "Missing search query" });

            var doc = await _off.SearchProductsAsync(q);
            if (doc == null) return StatusCode(503, new { message = "OpenFoodFacts unavailable" });

            // Build small projection
            var root = doc.RootElement;
            if (!root.TryGetProperty("products", out var products))
                return Ok(Array.Empty<object>());

            var results = products.EnumerateArray()
                .Select(p => new
                {
                    code = p.TryGetProperty("code", out var codeEl) ? codeEl.GetString() : (p.TryGetProperty("id", out var idEl) ? idEl.GetString() : null),
                    name = p.TryGetProperty("product_name", out var nameEl) ? nameEl.GetString() :
                           p.TryGetProperty("generic_name", out var genEl) ? genEl.GetString() : (p.TryGetProperty("product_name_en", out var enEl) ? enEl.GetString() : null),
                    imageUrl = p.TryGetProperty("image_url", out var imgEl) ? imgEl.GetString() :
                               p.TryGetProperty("image_front_url", out var img2El) ? img2El.GetString() : null,
                    ingredients_text = p.TryGetProperty("ingredients_text", out var ingEl) ? ingEl.GetString() :
                                       p.TryGetProperty("ingredients_text_en", out var ingEnEl) ? ingEnEl.GetString() : null,
                    allergens = p.TryGetProperty("allergens_tags", out var allEl)
                                ? allEl.EnumerateArray().Select(a => a.GetString()).Where(s => s != null).Select(s => s!.Replace("en:","")).ToArray()
                                : new string[0],
                    product_url = p.TryGetProperty("url", out var urlEl) ? urlEl.GetString() : null
                })
                .Where(x => !string.IsNullOrEmpty(x.name)) // filter out empties
                .ToList();

            return Ok(results);
        }

        /// <summary>
        /// Lookup a single product by barcode and return simplified object.
        /// GET /api/openfoodfacts/product/{barcode}
        /// </summary>
        [HttpGet("product/{barcode}")]
        public async Task<IActionResult> Product(string barcode)
        {
            var doc = await _off.GetProductByBarcodeAsync(barcode);
            if (doc == null) return StatusCode(503, new { message = "OpenFoodFacts unavailable" });

            var root = doc.RootElement;
            // product field exists for product endpoints
            var product = root.TryGetProperty("product", out var p) ? p : root;

            var result = new
            {
                code = product.TryGetProperty("code", out var codeEl) ? codeEl.GetString() : null,
                name = product.TryGetProperty("product_name", out var nameEl) ? nameEl.GetString() : null,
                imageUrl = product.TryGetProperty("image_url", out var imgEl) ? imgEl.GetString() : null,
                ingredients_text = product.TryGetProperty("ingredients_text", out var ingEl) ? ingEl.GetString() : null,
                allergens = product.TryGetProperty("allergens_tags", out var allEl)
                            ? allEl.EnumerateArray().Select(a => a.GetString()).Where(s => s != null).Select(s => s!.Replace("en:","")).ToArray()
                            : new string[0],
                product_url = product.TryGetProperty("url", out var urlEl) ? urlEl.GetString() : null
            };

            return Ok(result);
        }

        /// <summary>
        /// Optional: Import an OFF product into your local Snacks DB.
        /// POST /api/openfoodfacts/import/{barcode}
        /// </summary>
        [HttpPost("import/{barcode}")]
        [Authorize] // ensure only logged-in users can import (optional)
        public async Task<IActionResult> Import(string barcode)
        {
            var doc = await _off.GetProductByBarcodeAsync(barcode);
            if (doc == null) return StatusCode(503, new { message = "OpenFoodFacts unavailable" });

            var root = doc.RootElement;
            var product = root.TryGetProperty("product", out var p) ? p : root;

            var name = product.TryGetProperty("product_name", out var nameEl) ? nameEl.GetString() : null;
            if (string.IsNullOrWhiteSpace(name)) return BadRequest(new { message = "No product name returned" });

            var imageUrl = product.TryGetProperty("image_url", out var imgEl) ? imgEl.GetString() : null;
            var ingredients = product.TryGetProperty("ingredients_text", out var ingEl) ? ingEl.GetString() : null;
            var allergens = product.TryGetProperty("allergens_tags", out var allEl)
                ? allEl.EnumerateArray().Select(x => x.GetString()?.Replace("en:", "")?.ToLowerInvariant()).Where(s => !string.IsNullOrEmpty(s)).Distinct().ToArray()
                : Array.Empty<string>();

            // create snack
            var snack = new Snack { Name = name!, ImageUrl = imageUrl, Ingredients = ingredients };
            _db.Snacks.Add(snack);
            await _db.SaveChangesAsync();

            // map allergens into local Allergen table and create SnackAllergen links
            foreach (var tag in allergens)
            {
                if (string.IsNullOrWhiteSpace(tag)) continue;
                var local = _db.Allergens.FirstOrDefault(a => a.Name.ToLower() == tag);
                if (local == null)
                {
                    local = new Allergen { Name = tag! };
                    _db.Allergens.Add(local);
                    await _db.SaveChangesAsync();
                }

                _db.SnackAllergens.Add(new SnackAllergen { SnackId = snack.Id, AllergenId = local.Id });
            }
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Product), new { barcode = barcode }, new { snack.Id, snack.Name });
        }
    }
}
