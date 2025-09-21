using Microsoft.EntityFrameworkCore;

public class ProductoTallaRepository : IProductoTallaRepository
{
    private readonly AppDbContext _context;

    public ProductoTallaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductoTalla>> GetAllAsync()
    {
        return await _context.ProductoTallas.ToListAsync();
    }

    public async Task<ProductoTalla> GetByIdAsync(int id)
    {
        var productoTalla = await _context.ProductoTallas.FindAsync(id);
        if (productoTalla == null)
        {
            throw new InvalidOperationException($"ProductoTalla with id {id} not found.");
        }
        return productoTalla;
    }
}