using Microsoft.EntityFrameworkCore;
using Tienda_Online.DTOs;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductoDto>> GetAllProductosAsync()
    {
        return await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Genero)
            .Include(p => p.ProductoImagenes)
            .Select(p => new ProductoDto
            {
                Id = p.Id,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Slug = p.Slug,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                Tags = p.Tags,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre : string.Empty,
                GeneroId = p.GeneroId,
                GeneroNombre = p.Genero != null ? p.Genero.Nombre : string.Empty,
                Imagenes = p.ProductoImagenes.OrderBy(pi => pi.Orden).Select(pi => new ProductoImagenDto
                {
                    Id = pi.Id,
                    Url = pi.Url,
                    AltText = pi.AltText,
                    EsPrincipal = pi.EsPrincipal,
                    Orden = pi.Orden,
                    CreatedAt = pi.CreatedAt,
                    ProductoId = pi.ProductoId
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<ProductoDto>> GetAllProductosByGeneroAsync(int generoId)
    {
        return await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Genero)
            .Include(p => p.ProductoImagenes)
            .Where(p => p.GeneroId == generoId)
            .Select(p => new ProductoDto
            {
                Id = p.Id,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Slug = p.Slug,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                Tags = p.Tags,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre : string.Empty,
                GeneroId = p.GeneroId,
                GeneroNombre = p.Genero != null ? p.Genero.Nombre : string.Empty,
                Imagenes = p.ProductoImagenes.OrderBy(pi => pi.Orden).Select(pi => new ProductoImagenDto
                {
                    Id = pi.Id,
                    Url = pi.Url,
                    AltText = pi.AltText,
                    EsPrincipal = pi.EsPrincipal,
                    Orden = pi.Orden,
                    CreatedAt = pi.CreatedAt,
                    ProductoId = pi.ProductoId
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<ProductoDto>> GetAllProductosByCategoriaAsync(int categoriaId)
    {
        return await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Genero)
            .Include(p => p.ProductoImagenes)
            .Where(p => p.CategoriaId == categoriaId)
            .Select(p => new ProductoDto
            {
                Id = p.Id,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Slug = p.Slug,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                Tags = p.Tags,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre : string.Empty,
                GeneroId = p.GeneroId,
                GeneroNombre = p.Genero != null ? p.Genero.Nombre : string.Empty,
                Imagenes = p.ProductoImagenes.OrderBy(pi => pi.Orden).Select(pi => new ProductoImagenDto
                {
                    Id = pi.Id,
                    Url = pi.Url,
                    AltText = pi.AltText,
                    EsPrincipal = pi.EsPrincipal,
                    Orden = pi.Orden,
                    CreatedAt = pi.CreatedAt,
                    ProductoId = pi.ProductoId
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<ProductoDto?> GetProductoByIdAsync(int id)
    {
        return await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Genero)
            .Include(p => p.ProductoTallas)
            .Include(p => p.ProductoImagenes)
            .Where(p => p.Id == id)
            .Select(p => new ProductoDto
            {
                Id = p.Id,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Slug = p.Slug,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                Tags = p.Tags,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre : string.Empty,
                GeneroId = p.GeneroId,
                GeneroNombre = p.Genero != null ? p.Genero.Nombre : string.Empty,
                Tallas = p.ProductoTallas.Select(pt => new ProductoTallaDto
                {
                    Id = pt.Id,
                    Talla = pt.Talla,
                    Stock = pt.Stock
                }).ToList(),
                Imagenes = p.ProductoImagenes.OrderBy(pi => pi.Orden).Select(pi => new ProductoImagenDto
                {
                    Id = pi.Id,
                    Url = pi.Url,
                    AltText = pi.AltText,
                    EsPrincipal = pi.EsPrincipal,
                    Orden = pi.Orden,
                    CreatedAt = pi.CreatedAt,
                    ProductoId = pi.ProductoId
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProductoDto> CreateProductoAsync(CreateProductoDto dto)
    {
        var producto = new Producto
        {
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Slug = dto.Slug,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Stock = dto.Stock,
            Tags = dto.Tags,
            CategoriaId = dto.CategoriaId,
            GeneroId = dto.GeneroId
        };

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        return new ProductoDto
        {
            Id = producto.Id,
            Codigo = producto.Codigo,
            Nombre = producto.Nombre,
            Slug = producto.Slug,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            Stock = producto.Stock,
            Tags = producto.Tags,
            CategoriaId = producto.CategoriaId,
            CategoriaNombre = (await _context.Categorias.FindAsync(producto.CategoriaId))!.Nombre,
            GeneroId = producto.GeneroId,
            GeneroNombre = (await _context.Generos.FindAsync(producto.GeneroId))!.Nombre
        };
    }
}
