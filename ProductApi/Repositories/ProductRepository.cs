using Microsoft.EntityFrameworkCore;
using ProductApi.Interfaces;
using ProductApi.Models;
using ProductApi.SqlConfiguration;

namespace ProductApi.Repositories
{
  public class ProductRepository : IRepository<Producto>
  {
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
      => _context = context;

    public async Task<IEnumerable<Producto>> GetAllAsync()
      => await _context.Productos.AsNoTracking().ToListAsync();

    public async Task<Producto> GetByIdAsync(int id)
      => await _context.Productos.FindAsync(id);

    public async Task CreateAsync(Producto entity)
      => await _context.Productos.AddAsync(entity);

    public void Update(Producto entity)
    {
      _context.Productos.Attach(entity);
      _context.Entry(entity).State = EntityState.Modified;
    }

    public void Delete(Producto entity)
      => _context.Productos.Remove(entity);

    public IEnumerable<Producto> SearchElements(Func<Producto, bool> filter)
      => _context.Productos.Where(filter);

    public async Task SaveAsync()
      => await _context.SaveChangesAsync();

  }
}
