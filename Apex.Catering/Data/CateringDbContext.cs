using Microsoft.EntityFrameworkCore;
using static System.Collections.Specialized.BitVector32;

namespace Apex.Catering.Data
{
    public class CateringDbContext : DbContext
    {
        public DbSet<Menu> Menu { get; set; }
        public DbSet<FoodItems> FoodItems { get; set; }
        public DbSet<MenuFoodItems> MenuFoodItems { get; set; }
        public DbSet<FoodBooking> FoodBooking { get; set; }
        private string DbPath { get; set; } = string.Empty;
        
        public CateringDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "apex.catering.db");
        }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite($"Data Source={DbPath}");
    }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MenuFoodItems>()
                .HasKey(mfi => new { mfi.MenuId, mfi.FoodId });

            builder.Entity<FoodBooking>(entity =>
            {
                entity.HasKey(fb => fb.FoodBookingId);


                entity.HasOne<Menu>()
                      .WithMany()
                      .HasForeignKey(fb => fb.MenuId);
            });
        }
    }
}