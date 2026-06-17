using DayCareConnect.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DayCareConnect.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Child> Children { get; set; }
    }
}
