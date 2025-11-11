using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ElectronicLibraryAdmin.Models
{
    public class IdentityOnlyContext : IdentityDbContext<IdentityUser>
    {
        public IdentityOnlyContext(DbContextOptions<IdentityOnlyContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}