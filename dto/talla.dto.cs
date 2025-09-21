public class ProductoTallaDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string Talla { get; set; } = null!;
        public int Stock { get; set; }
    }

    public class CreateProductoTallaDto
    {
        public int ProductoId { get; set; }
        public string Talla { get; set; } = null!;
        public int Stock { get; set; }
    }