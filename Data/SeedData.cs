using System;
using System.Collections.Generic;
using System.Linq;
using TermProject.Models;

namespace TermProject.Data
{
    public static class SeedData
    {
        public static void EnsureSeedData(ApplicationDbContext db)
        {
            if (db.Allergens.Any() || db.Snacks.Any()) return;

            var aNuts = new Allergen { Name = "Nuts" };
            var aGluten = new Allergen { Name = "Gluten" };
            var aDairy = new Allergen { Name = "Dairy" };
            var aSoy = new Allergen { Name = "Soy" };

            db.Allergens.AddRange(aNuts, aGluten, aDairy, aSoy);
            db.SaveChanges();

            var s1 = new Snack
            {
                Name = "Crunchy Nut Granola",
                ImageUrl = "/images/granola.jpg",
                Ingredients = "Oats, sugar, almonds, honey"
            };
            var s2 = new Snack
            {
                Name = "Choco Crisp",
                ImageUrl = "/images/chococrisp.jpg",
                Ingredients = "Cocoa, wheat flour, milk powder"
            };
            var s3 = new Snack
            {
                Name = "Salted Trail Mix",
                ImageUrl = "/images/trailmix.jpg",
                Ingredients = "Peanuts, almonds, raisins"
            };

            db.Snacks.AddRange(s1, s2, s3);
            db.SaveChanges();

            // SnackAllergen links
            db.SnackAllergens.AddRange(
                new SnackAllergen { SnackId = s1.Id, AllergenId = aNuts.Id },
                new SnackAllergen { SnackId = s1.Id, AllergenId = aGluten.Id },
                new SnackAllergen { SnackId = s2.Id, AllergenId = aGluten.Id },
                new SnackAllergen { SnackId = s2.Id, AllergenId = aDairy.Id },
                new SnackAllergen { SnackId = s3.Id, AllergenId = aNuts.Id }
            );

            db.SaveChanges();
        }
    }
}
