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
    public int UserId { get; set; }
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