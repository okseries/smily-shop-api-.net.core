public class ItemDto
{
    public int Id { get; set; }
    public int OrdenId { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = null!;
    public int? ProductoTallaId { get; set; }
    public string? Talla { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
}

public class CreateItemDto
{
    public int ProductoId { get; set; }
    public int? ProductoTallaId { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
}