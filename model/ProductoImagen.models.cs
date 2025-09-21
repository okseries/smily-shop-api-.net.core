public class ProductoImagen
{
    public int Id { get; set; }
    public string Url { get; set; } = null!;
    public string? AltText { get; set; }
    public bool EsPrincipal { get; set; }
    public int Orden { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // FK
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
}