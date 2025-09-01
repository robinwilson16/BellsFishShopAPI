using BellsFishShopAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BellsFishShopAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Contact> Contact { get; set; }
        public DbSet<Facility> Facility { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<MenuCategory> MenuCategory { get; set; }
        public DbSet<MenuItem> MenuItem { get; set; }
        public DbSet<OpeningDay> OpeningDay { get; set; }
        public DbSet<Outlet> Outlet { get; set; }
        public DbSet<OutletOpeningTime> OutletOpeningTime { get; set; }
        public DbSet<OutletFacility> OutletFacility { get; set; }
    }
}
