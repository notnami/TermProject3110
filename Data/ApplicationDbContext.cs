using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TermProject.Models;

namespace TermProject.Data
{
    /// EF Core DbContext. Contains DbSets and relationship configurations.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Snack> Snacks { get; set; }
        public DbSet<Allergen> Allergens { get; set; }
        public DbSet<SnackAllergen> SnackAllergens { get; set; }
        public DbSet<Favorite> Favorites { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // composite key for join SnackAllergen
            builder.Entity<SnackAllergen>()
                .HasKey(sa => new { sa.SnackId, sa.AllergenId });

            builder.Entity<SnackAllergen>()
                .HasOne(sa => sa.Snack)
                .WithMany(s => s.SnackAllergens)
                .HasForeignKey(sa => sa.SnackId);

            builder.Entity<SnackAllergen>()
                .HasOne(sa => sa.Allergen)
                .WithMany(a => a.SnackAllergens)
                .HasForeignKey(sa => sa.AllergenId);

            // composite key for Favorite (user <-> snack)
            builder.Entity<Favorite>()
                .HasKey(f => new { f.ApplicationUserId, f.SnackId });

            builder.Entity<Favorite>()
                .HasOne(f => f.ApplicationUser)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.ApplicationUserId);

            builder.Entity<Favorite>()
                .HasOne(f => f.Snack)
                .WithMany(s => s.Favorites)
                .HasForeignKey(f => f.SnackId);
        }
    }
}
