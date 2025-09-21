public class ProductoTalla
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string Talla { get; set; } = null!;
        public int Stock { get; set; }

        // Relación
        public Producto? Producto { get; set; }
        public ICollection<Item> Items { get; set; } = [];
    }