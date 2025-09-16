using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A1_Gerry_Vilda.Models;

namespace PF_LAB3_BSIT31A1_Gerry_Vilda.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options)
            : base(options)
        { }

        public DbSet<Card> Cards { get; set; }   // or whatever your model is named
    }
}
