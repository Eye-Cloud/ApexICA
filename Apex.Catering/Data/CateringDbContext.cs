using Microsoft.EntityFrameworkCore;

namespace Apex.Catering.Data

{
    public class CateringDbContext : DbContext
    {
        public string DbPath { get; }

        public CateringDbContext(DbContextOptions<CateringDbContext> options) : base(options)
        {
        }

        public DbSet<FoodItems> FoodItems => Set<FoodItems>();
        public DbSet<Menu> Menu => Set<Menu>();
        public DbSet<FoodBooking> FoodBookings => Set<FoodBooking>();
        public DbSet<MenuFoodItems> MenuFoodItems => Set<MenuFoodItems>();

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
            //Catering Tables (Defined keys here for readability flow)
            base.OnModelCreating(builder);

            builder.Entity<FoodBooking>()
                .HasKey(fb => fb.FoodBookingId);

            builder.Entity<Menu>()
                .HasKey(m => m.MenuId);

            builder.Entity<FoodItems>()
                .HasKey(fi => fi.FoodId);

            // Composite Key
            builder.Entity<MenuFoodItems>()
                .HasKey(mfi => new { mfi.MenuId, mfi.FoodId });

        }
    }
}