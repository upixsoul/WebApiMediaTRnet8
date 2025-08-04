using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApiMediaTRnet8.Domain.Entities;

namespace WebApiMediaTRnet8.Infrastructure.Data
{
    // Infrastructure/Data/AppDbContext.cs
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {}
        public DbSet<Product> Products { get; set; }
    }
        
}
