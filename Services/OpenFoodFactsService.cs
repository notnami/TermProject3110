using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TermProject.Services
{
    /// product search & product lookup
    public class OpenFoodFactsService
    {
        private readonly HttpClient _http;

        public OpenFoodFactsService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://world.openfoodfacts.org/");
        }

        /// search products by name 
        public async Task<JsonDocument?> SearchProductsAsync(string query)
        {
            var url = $"cgi/search.pl?search_terms={Uri.EscapeDataString(query)}&search_simple=1&action=process&json=1";

            var res = await _http.GetAsync(url);
            if (!res.IsSuccessStatusCode) return null;

            var stream = await res.Content.ReadAsStreamAsync();
            return await JsonDocument.ParseAsync(stream);
        }

        /// lookup product by barcode
        public async Task<JsonDocument?> GetProductByBarcodeAsync(string barcode)
        {
            var res = await _http.GetAsync($"api/v0/product/{barcode}.json");
            if (!res.IsSuccessStatusCode) return null;

            var stream = await res.Content.ReadAsStreamAsync();
            return await JsonDocument.ParseAsync(stream);
        }
    }
}
