public class Item
    {
        public int Id { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

        // FK
        public int OrdenId { get; set; }
        public Orden? Orden { get; set; }

        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        public int? TallaId { get; set; }
        public ProductoTalla? ProductoTalla { get; set; }
    }