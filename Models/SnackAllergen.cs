namespace TermProject.Models
{
    public class SnackAllergen
    {
        public int SnackId { get; set; }
        public Snack? Snack { get; set; } // navigation can be nullable for EF

        public int AllergenId { get; set; }
        public Allergen? Allergen { get; set; } // navigation can be nullable for EF
    }
}
