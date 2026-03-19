using Microsoft.EntityFrameworkCore;
using EnhanzerAPI.Models;

namespace EnhanzerAPI.Data
{
    public class EnhanzerDbContext : DbContext
    {
        public EnhanzerDbContext(DbContextOptions<EnhanzerDbContext> options) : base(options)
        {
        }

        public DbSet<LocationDetail> LocationDetails { get; set; }
        public DbSet<PurchaseBillItem> PurchaseBillItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LocationDetail>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<PurchaseBillItem>()
                .HasKey(x => x.Id);
        }
    }
}
