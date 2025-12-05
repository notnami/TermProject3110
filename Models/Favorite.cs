namespace TermProject.Models
{
    public class Favorite
    {
        public string ApplicationUserId { get; set; } = null!; 
        public ApplicationUser? ApplicationUser { get; set; } 
        public int SnackId { get; set; }
        public Snack? Snack { get; set; } 
    }
}
