using System.Collections.Generic;
using TermProject.Models;

namespace TermProject.ViewModels
{
    public class SnackIndexViewModel
    {
        public IEnumerable<Snack> Snacks { get; set; } = new List<Snack>();
        public IEnumerable<Allergen> Allergens { get; set; } = new List<Allergen>();

        public string? Search { get; set; }
        public int? AllergenId { get; set; }
    }
}
