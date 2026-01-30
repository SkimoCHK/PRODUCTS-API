using Microsoft.EntityFrameworkCore;
using ProductApi.Models;

namespace ProductApi.SqlConfiguration
{
  public class AppDbContext : DbContext
  {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Producto> Productos { get; set; }
  }
}
