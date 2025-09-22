public class OrdenDto
{
    public int Id { get; set; }
    public string NumeroOrden { get; set; } = null!;
    public int UserId { get; set; }
    public string UsuarioNombre { get; set; } = null!;
    public decimal Itebis { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Total { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = null!;
    public List<ItemDto> Items { get; set; } = [];
    public PagoDto? Pago { get; set; }
    public DatosEnvioDto? DatosEnvio { get; set; }
}

public class CreateOrdenDto
{
    public int? UserId { get; set; } // Opcional - se obtendrá del token JWT
    public List<CreateItemDto> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal Itebis { get; set; }
    public decimal Total { get; set; }
    public CreatePagoDto Pago { get; set; } = null!;
    public CreateDatosEnvioDto DatosEnvio { get; set; } = null!;
}

public class PagoDto
{
    public int Id { get; set; }
    public string MetodoPago { get; set; } = null!;
    public decimal Monto { get; set; }
    public string Estado { get; set; } = null!;
    public DateTime FechaPago { get; set; }
    public string? NumeroTransaccion { get; set; }
}

public class CreatePagoDto
{
    public string MetodoPago { get; set; } = null!;
    public decimal Monto { get; set; }
    public string? DatosPago { get; set; }
}

public class DatosEnvioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public string Ciudad { get; set; } = null!;
    public string CodigoPostal { get; set; } = null!;
    public string? Notas { get; set; }
}

public class CreateDatosEnvioDto
{
    public string Nombre { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public string Ciudad { get; set; } = null!;
    public string CodigoPostal { get; set; } = null!;
    public string? Notas { get; set; }
}

public class ActualizarEstadoDto
{
    public string Estado { get; set; } = null!;
}

// ===================================================================
// DTOs para Procesamiento de Pagos
// ===================================================================

public class ProcesarPagoDto
{
    public string MetodoPago { get; set; } = null!; // tarjeta, paypal, transferencia, etc.
    public decimal Monto { get; set; }
    public string? DatosPago { get; set; } // JSON con datos específicos del método
    public string? NumeroTransaccion { get; set; } // ID de transacción externa
}

public class ActualizarPagoDto
{
    public string Estado { get; set; } = null!; // pendiente, procesando, completado, fallido, cancelado, reembolsado
    public string? NumeroTransaccion { get; set; }
    public string? MotivoFallo { get; set; } // En caso de fallo
    public string? NotasAdicionales { get; set; }
}

public class RespuestaPagoDto
{
    public int Id { get; set; }
    public string MetodoPago { get; set; } = null!;
    public decimal Monto { get; set; }
    public string Estado { get; set; } = null!;
    public DateTime FechaPago { get; set; }
    public string? NumeroTransaccion { get; set; }
    public string? OrdenNumero { get; set; }
    public bool ExitoTransaccion { get; set; }
    public string? MensajeResultado { get; set; }
}

// DTOs para simulación de pasarelas de pago
public class SimulacionTarjetaDto
{
    public string NumeroTarjeta { get; set; } = null!;
    public string FechaExpiracion { get; set; } = null!; // MM/YY
    public string CVV { get; set; } = null!;
    public string NombreTitular { get; set; } = null!;
    public decimal Monto { get; set; }
}

public class SimulacionPayPalDto
{
    public string EmailCuenta { get; set; } = null!;
    public decimal Monto { get; set; }
    public string? DescripcionCompra { get; set; }
}

public class SimulacionTransferenciaDto
{
    public string CuentaBancaria { get; set; } = null!;
    public string Banco { get; set; } = null!;
    public decimal Monto { get; set; }
    public string? Concepto { get; set; }
}