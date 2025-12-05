using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TermProject.Models
{
        public class Snack
    {
        public int Id { get; set; }
        [Required, StringLength(200)]
        public string Name { get; set; } = null!; 
        public string? ImageUrl { get; set; }
        [DataType(DataType.MultilineText)]
        public string? Ingredients { get; set; } 
        public ICollection<SnackAllergen> SnackAllergens { get; set; } = new List<SnackAllergen>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
