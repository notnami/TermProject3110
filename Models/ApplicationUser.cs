using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace TermProject.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
