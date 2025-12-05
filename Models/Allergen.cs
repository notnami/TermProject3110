using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TermProject.Models
{
    public class Allergen
    {
           public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; } = null!;
        public ICollection<SnackAllergen> SnackAllergens { get; set; } = new List<SnackAllergen>();
    }
}
