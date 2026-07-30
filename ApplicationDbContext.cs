using Microsoft.EntityFrameworkCore;
using Nestora.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace Nestora.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Property> Properties { get; set; }

        public DbSet<PropertyImage> PropertyImages { get; set; }

        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<ContactMessages> ContactMessages { get; set; }

        public DbSet<OwnerMessages> OwnerMessages { get; set; }
    }
}