using Microsoft.EntityFrameworkCore;
using VTS.WebAPI.Models;

namespace VTS.WebAPI.Data
{
    public class VtsDbContext : DbContext
    {
        public VtsDbContext(DbContextOptions<VtsDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
    }
}
