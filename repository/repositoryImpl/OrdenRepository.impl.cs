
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
        // Validar que el UserId esté presente (debe ser asignado por el controlador)
        if (!createOrdenDto.UserId.HasValue || createOrdenDto.UserId.Value <= 0)
        {
            throw new ArgumentException("UserId es requerido y debe ser válido");
        }

        var numeroOrden = $"ORD-{DateTime.Now:yyyy-MM-dd}-{DateTime.Now.Ticks}";

        var orden = new Orden
        {
            NumeroOrden = numeroOrden,
            UserId = createOrdenDto.UserId.Value, // Usar .Value ya que validamos que no es null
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

    // ===================================================================
    // Métodos para Procesamiento de Pagos
    // ===================================================================

    public async Task<RespuestaPagoDto> ProcesarPagoAsync(int ordenId, int userId, ProcesarPagoDto procesarPagoDto)
    {
        // Buscar la orden y verificar que pertenezca al usuario
        var orden = await _context.Ordenes
            .Include(o => o.Pago)
            .Include(o => o.Usuario)
            .FirstOrDefaultAsync(o => o.Id == ordenId && o.UserId == userId);

        if (orden == null)
        {
            throw new Exception("Orden no encontrada o no pertenece al usuario");
        }

        // Verificar que la orden esté en estado que permita procesar pago
        if (orden.Estado != "pendiente" && orden.Estado != "confirmado")
        {
            throw new Exception($"La orden está en estado '{orden.Estado}' y no se puede procesar el pago");
        }

        // Verificar si ya existe un pago procesado exitosamente
        if (orden.Pago != null && orden.Pago.Estado == "completado")
        {
            throw new Exception("Esta orden ya tiene un pago completado");
        }

        // Verificar que el monto coincida con el total de la orden
        if (procesarPagoDto.Monto != orden.Total)
        {
            throw new Exception($"El monto del pago ({procesarPagoDto.Monto}) no coincide con el total de la orden ({orden.Total})");
        }

        // Simular procesamiento del pago según el método
        var resultadoSimulacion = await SimularProcesamientoPago(procesarPagoDto);

        // Actualizar o crear el pago
        Pago pago;
        if (orden.Pago != null)
        {
            // Actualizar pago existente
            pago = orden.Pago;
            pago.MetodoPago = procesarPagoDto.MetodoPago;
            pago.Monto = procesarPagoDto.Monto;
            pago.Estado = resultadoSimulacion.Estado;
            pago.FechaPago = DateTime.UtcNow;
            pago.NumeroTransaccion = resultadoSimulacion.NumeroTransaccion ?? procesarPagoDto.NumeroTransaccion;
            pago.DatosPago = procesarPagoDto.DatosPago;
        }
        else
        {
            // Crear nuevo pago
            pago = new Pago
            {
                OrdenId = ordenId,
                MetodoPago = procesarPagoDto.MetodoPago,
                Monto = procesarPagoDto.Monto,
                Estado = resultadoSimulacion.Estado,
                FechaPago = DateTime.UtcNow,
                NumeroTransaccion = resultadoSimulacion.NumeroTransaccion ?? procesarPagoDto.NumeroTransaccion,
                DatosPago = procesarPagoDto.DatosPago
            };
            _context.Pagos.Add(pago);
        }

        // Si el pago fue exitoso, actualizar estado de la orden
        if (resultadoSimulacion.Estado == "completado")
        {
            orden.Estado = "confirmado";
        }
        else if (resultadoSimulacion.Estado == "fallido")
        {
            orden.Estado = "pendiente"; // Permitir reintento
        }

        await _context.SaveChangesAsync();

        return new RespuestaPagoDto
        {
            Id = pago.Id,
            MetodoPago = pago.MetodoPago,
            Monto = pago.Monto,
            Estado = pago.Estado,
            FechaPago = pago.FechaPago,
            NumeroTransaccion = pago.NumeroTransaccion,
            OrdenNumero = orden.NumeroOrden,
            ExitoTransaccion = pago.Estado == "completado",
            MensajeResultado = resultadoSimulacion.Mensaje
        };
    }

    public async Task<RespuestaPagoDto> ActualizarEstadoPagoAsync(int ordenId, int userId, ActualizarPagoDto actualizarPagoDto)
    {
        var orden = await _context.Ordenes
            .Include(o => o.Pago)
            .FirstOrDefaultAsync(o => o.Id == ordenId && o.UserId == userId);

        if (orden == null)
        {
            throw new Exception("Orden no encontrada o no pertenece al usuario");
        }

        if (orden.Pago == null)
        {
            throw new Exception("Esta orden no tiene información de pago");
        }

        // Actualizar estado del pago
        orden.Pago.Estado = actualizarPagoDto.Estado;
        
        if (!string.IsNullOrEmpty(actualizarPagoDto.NumeroTransaccion))
        {
            orden.Pago.NumeroTransaccion = actualizarPagoDto.NumeroTransaccion;
        }

        // Actualizar estado de la orden según el estado del pago
        switch (actualizarPagoDto.Estado.ToLower())
        {
            case "completado":
                orden.Estado = "confirmado";
                break;
            case "fallido":
            case "cancelado":
                orden.Estado = "pendiente";
                break;
            case "reembolsado":
                orden.Estado = "cancelado";
                break;
        }

        await _context.SaveChangesAsync();

        return new RespuestaPagoDto
        {
            Id = orden.Pago.Id,
            MetodoPago = orden.Pago.MetodoPago,
            Monto = orden.Pago.Monto,
            Estado = orden.Pago.Estado,
            FechaPago = orden.Pago.FechaPago,
            NumeroTransaccion = orden.Pago.NumeroTransaccion,
            OrdenNumero = orden.NumeroOrden,
            ExitoTransaccion = orden.Pago.Estado == "completado",
            MensajeResultado = $"Estado del pago actualizado a: {actualizarPagoDto.Estado}"
        };
    }

    public async Task<PagoDto?> GetPagoByOrdenIdAsync(int ordenId, int userId)
    {
        var orden = await _context.Ordenes
            .Include(o => o.Pago)
            .FirstOrDefaultAsync(o => o.Id == ordenId && o.UserId == userId);

        if (orden?.Pago == null)
        {
            return null;
        }

        return new PagoDto
        {
            Id = orden.Pago.Id,
            MetodoPago = orden.Pago.MetodoPago,
            Monto = orden.Pago.Monto,
            Estado = orden.Pago.Estado,
            FechaPago = orden.Pago.FechaPago,
            NumeroTransaccion = orden.Pago.NumeroTransaccion
        };
    }

    // ===================================================================
    // Simuladores de Pasarelas de Pago
    // ===================================================================

    private async Task<(string Estado, string? NumeroTransaccion, string Mensaje)> SimularProcesamientoPago(ProcesarPagoDto procesarPagoDto)
    {
        // Simular tiempo de procesamiento
        await Task.Delay(1000);

        string numeroTransaccion = $"TXN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";

        return procesarPagoDto.MetodoPago.ToLower() switch
        {
            "tarjeta" => SimularPagoTarjeta(procesarPagoDto, numeroTransaccion),
            "paypal" => SimularPagoPayPal(procesarPagoDto, numeroTransaccion),
            "transferencia" => SimularTransferencia(procesarPagoDto, numeroTransaccion),
            "efectivo" => ("pendiente", numeroTransaccion, "Pago en efectivo registrado, pendiente de confirmación"),
            "contrareembolso" => ("pendiente", numeroTransaccion, "Pago contra reembolso registrado"),
            "bizum" => SimularPagoBizum(procesarPagoDto, numeroTransaccion),
            _ => ("fallido", null, "Método de pago no soportado")
        };
    }

    private static (string Estado, string NumeroTransaccion, string Mensaje) SimularPagoTarjeta(ProcesarPagoDto pago, string numeroTransaccion)
    {
        // Simulación: 90% de éxito, 10% de fallo
        bool exito = Random.Shared.Next(1, 101) <= 90;
        
        if (exito)
        {
            return ("completado", numeroTransaccion, "Pago con tarjeta procesado exitosamente");
        }
        else
        {
            var motivos = new[] { "Fondos insuficientes", "Tarjeta expirada", "Banco rechazó la transacción", "CVV incorrecto" };
            string motivo = motivos[Random.Shared.Next(motivos.Length)];
            return ("fallido", numeroTransaccion, $"Pago rechazado: {motivo}");
        }
    }

    private static (string Estado, string NumeroTransaccion, string Mensaje) SimularPagoPayPal(ProcesarPagoDto pago, string numeroTransaccion)
    {
        // Simulación: 95% de éxito
        bool exito = Random.Shared.Next(1, 101) <= 95;
        
        return exito 
            ? ("completado", $"PP-{numeroTransaccion}", "Pago PayPal procesado exitosamente")
            : ("fallido", numeroTransaccion, "PayPal: Error en la cuenta o fondos insuficientes");
    }

    private static (string Estado, string NumeroTransaccion, string Mensaje) SimularTransferencia(ProcesarPagoDto pago, string numeroTransaccion)
    {
        // Las transferencias normalmente quedan pendientes hasta confirmación bancaria
        return ("pendiente", $"TRANS-{numeroTransaccion}", "Transferencia registrada, pendiente de confirmación bancaria");
    }

    private static (string Estado, string NumeroTransaccion, string Mensaje) SimularPagoBizum(ProcesarPagoDto pago, string numeroTransaccion)
    {
        // Simulación: 92% de éxito
        bool exito = Random.Shared.Next(1, 101) <= 92;
        
        return exito 
            ? ("completado", $"BZ-{numeroTransaccion}", "Pago Bizum procesado exitosamente")
            : ("fallido", numeroTransaccion, "Bizum: Error en la operación o límite excedido");
    }
}