
using Microsoft.EntityFrameworkCore;

public class OrdenRepository : IOrdenRepository
{
    private readonly AppDbContext _context;

    public OrdenRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrdenDto>> GetAllAsync()
    {
        return await _context.Ordenes
            .Include(o => o.Usuario)
            .Include(o => o.Items)
                .ThenInclude(i => i.Producto)
            .Include(o => o.Items)
                .ThenInclude(i => i.ProductoTalla)
            .Include(o => o.Pago)
            .Include(o => o.DatosEnvio)
            .Select(o => MapToDto(o))
            .ToListAsync();
    }

    public async Task<OrdenDto?> GetByIdAsync(int id)
    {
        var orden = await _context.Ordenes
            .Include(o => o.Usuario)
            .Include(o => o.Items)
                .ThenInclude(i => i.Producto)
            .Include(o => o.Items)
                .ThenInclude(i => i.ProductoTalla)
            .Include(o => o.Pago)
            .Include(o => o.DatosEnvio)
            .FirstOrDefaultAsync(o => o.Id == id);

        return orden == null ? null : MapToDto(orden);
    }

    public async Task<IEnumerable<OrdenDto>> GetByUserIdAsync(int userId)
    {
        return await _context.Ordenes
            .Include(o => o.Usuario)
            .Include(o => o.Items)
                .ThenInclude(i => i.Producto)
            .Include(o => o.Items)
                .ThenInclude(i => i.ProductoTalla)
            .Include(o => o.Pago)
            .Include(o => o.DatosEnvio)
            .Where(o => o.UserId == userId)
            .Select(o => MapToDto(o))
            .ToListAsync();
    }

    public async Task<OrdenDto> CreateOrdenAsync(CreateOrdenDto createOrdenDto)
    {
        var numeroOrden = $"ORD-{DateTime.Now:yyyy-MM-dd}-{DateTime.Now.Ticks}";

        var orden = new Orden
        {
            NumeroOrden = numeroOrden,
            UserId = createOrdenDto.UserId,
            Subtotal = createOrdenDto.Subtotal,
            Itebis = createOrdenDto.Itebis,
            Total = createOrdenDto.Total,
            Fecha = DateTime.UtcNow,
            Estado = "pendiente"
        };

        _context.Ordenes.Add(orden);
        await _context.SaveChangesAsync();

        // Crear items
        foreach (var itemDto in createOrdenDto.Items)
        {
            var item = new Item
            {
                OrdenId = orden.Id,
                ProductoId = itemDto.ProductoId,
                TallaId = itemDto.ProductoTallaId,
                Cantidad = itemDto.Cantidad,
                Precio = itemDto.Precio
            };
            _context.Items.Add(item);
        }

        // Crear pago
        var pago = new Pago
        {
            OrdenId = orden.Id,
            MetodoPago = createOrdenDto.Pago.MetodoPago,
            Monto = createOrdenDto.Pago.Monto,
            Estado = "pendiente",
            FechaPago = DateTime.UtcNow,
            DatosPago = createOrdenDto.Pago.DatosPago
        };
        _context.Pagos.Add(pago);

        // Crear datos de envío
        var datosEnvio = new DatosEnvio
        {
            OrdenId = orden.Id,
            Nombre = createOrdenDto.DatosEnvio.Nombre,
            Telefono = createOrdenDto.DatosEnvio.Telefono,
            Direccion = createOrdenDto.DatosEnvio.Direccion,
            Ciudad = createOrdenDto.DatosEnvio.Ciudad,
            CodigoPostal = createOrdenDto.DatosEnvio.CodigoPostal,
            Notas = createOrdenDto.DatosEnvio.Notas
        };
        _context.DatosEnvios.Add(datosEnvio);

        await _context.SaveChangesAsync();

        // Retornar la orden completa
        return await GetByIdAsync(orden.Id) ?? throw new InvalidOperationException("Error al crear la orden");
    }

    public async Task<OrdenDto> UpdateEstadoAsync(int id, ActualizarEstadoDto actualizarEstadoDto)
    {
        var orden = await _context.Ordenes.FindAsync(id);
        if (orden == null)
        {
            throw new InvalidOperationException($"Orden with id {id} not found.");
        }

        orden.Estado = actualizarEstadoDto.Estado;
        await _context.SaveChangesAsync();

        return await GetByIdAsync(id) ?? throw new InvalidOperationException("Error al actualizar la orden");
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var orden = await _context.Ordenes.FindAsync(id);
        if (orden == null)
        {
            return false;
        }

        _context.Ordenes.Remove(orden);
        await _context.SaveChangesAsync();
        return true;
    }

    private static OrdenDto MapToDto(Orden orden)
    {
        return new OrdenDto
        {
            Id = orden.Id,
            NumeroOrden = orden.NumeroOrden,
            UserId = orden.UserId,
            UsuarioNombre = orden.Usuario?.Nombre ?? "Usuario no encontrado",
            Subtotal = orden.Subtotal,
            Itebis = orden.Itebis,
            Total = orden.Total,
            Fecha = orden.Fecha,
            Estado = orden.Estado,
            Items = orden.Items.Select(i => new ItemDto
            {
                Id = i.Id,
                OrdenId = i.OrdenId,
                ProductoId = i.ProductoId,
                ProductoNombre = i.Producto?.Nombre ?? "Producto no encontrado",
                ProductoTallaId = i.TallaId,
                Talla = i.ProductoTalla?.Talla ?? "N/A",
                Cantidad = i.Cantidad,
                Precio = i.Precio,
                Subtotal = i.Precio * i.Cantidad
            }).ToList(),
            Pago = orden.Pago == null ? null : new PagoDto
            {
                Id = orden.Pago.Id,
                MetodoPago = orden.Pago.MetodoPago,
                Monto = orden.Pago.Monto,
                Estado = orden.Pago.Estado,
                FechaPago = orden.Pago.FechaPago,
                NumeroTransaccion = orden.Pago.NumeroTransaccion
            },
            DatosEnvio = orden.DatosEnvio == null ? null : new DatosEnvioDto
            {
                Id = orden.DatosEnvio.Id,
                Nombre = orden.DatosEnvio.Nombre,
                Telefono = orden.DatosEnvio.Telefono,
                Direccion = orden.DatosEnvio.Direccion,
                Ciudad = orden.DatosEnvio.Ciudad,
                CodigoPostal = orden.DatosEnvio.CodigoPostal,
                Notas = orden.DatosEnvio.Notas
            }
        };
    }
}