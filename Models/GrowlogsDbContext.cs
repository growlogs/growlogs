using GrowlogsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GrowlogsApp.Models
{
    public class GrowlogsDbContext : DbContext
    {
        public GrowlogsDbContext(DbContextOptions<GrowlogsDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Strain> Strains { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<GrowSession> GrowSessions { get; set; }
        public DbSet<Plant> Plants { get; set; }
    }
}
