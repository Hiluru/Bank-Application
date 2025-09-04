using Bank_Application.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bank_Application.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<User> users { get; set; }
    }
}
