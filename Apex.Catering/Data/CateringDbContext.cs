using Microsoft.EntityFrameworkCore;

namespace Apex.Catering.Data

{
    public class CateringDbContext : DbContext
    {
        public CateringDbContext(DbContextOptions<CateringDbContext> options) : base(options)
        {
        }

        public DbSet<FoodItems> FoodItems => Set<FoodItems>();
        public DbSet<Menu> Menu => Set<Menu>();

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