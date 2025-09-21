public class Pago
{
    public int Id { get; set; }
    public string MetodoPago { get; set; } = null!; // efectivo, tarjeta_credito, tarjeta_debito, transferencia
    public decimal Monto { get; set; }
    public string Estado { get; set; } = "pendiente"; // pendiente, completado, fallido, reembolsado
    public DateTime FechaPago { get; set; }
    public string? NumeroTransaccion { get; set; }
    public string? DatosPago { get; set; } // JSON con datos específicos del método de pago

    // FK
    public int OrdenId { get; set; }
    public Orden? Orden { get; set; }
}

public class DatosEnvio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public string Ciudad { get; set; } = null!;
    public string CodigoPostal { get; set; } = null!;
    public string? Notas { get; set; }

    // FK
    public int OrdenId { get; set; }
    public Orden? Orden { get; set; }
}