using Microsoft.EntityFrameworkCore;
using Catalog.DAL.Entities;
namespace Catalog.DAL.EF
{
    public class EmergencyContext : DbContext
    {
        public DbSet<EmergencyEvent> EmergencyEvents { get; set; }
        public DbSet<Location> Locations { get; set; }
        public EmergencyContext(DbContextOptions options) : base(options) { }
    }
}