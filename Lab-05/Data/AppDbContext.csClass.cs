using Microsoft.EntityFrameworkCore;
using БПтД_ЛБ_5.Models;

namespace БПтД_ЛБ_5.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
    }
}
