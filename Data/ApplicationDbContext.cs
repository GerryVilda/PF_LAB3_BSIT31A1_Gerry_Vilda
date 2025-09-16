using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PF_LAB3_BSIT31A1_Gerry_Vilda.Data   // match your project namespace
{
    // ✅ Use IdentityUser directly
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // You can add additional DbSets here, e.g.:
        // public DbSet<Card> Cards { get; set; }
    }
}
