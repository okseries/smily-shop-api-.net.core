namespace Tienda_Online.DTOs
{
    public class ProductoImagenDto
    {
        public int Id { get; set; }
        public string Url { get; set; } = null!;
        public string? AltText { get; set; }
        public bool EsPrincipal { get; set; }
        public int Orden { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ProductoId { get; set; }
    }

    public class CreateProductoImagenDto
    {
        public string Url { get; set; } = null!;
        public string? AltText { get; set; }
        public bool EsPrincipal { get; set; }
        public int Orden { get; set; }
        public int ProductoId { get; set; }
    }

    public class UpdateProductoImagenDto
    {
        public string? Url { get; set; }
        public string? AltText { get; set; }
        public bool? EsPrincipal { get; set; }
        public int? Orden { get; set; }
    }
}