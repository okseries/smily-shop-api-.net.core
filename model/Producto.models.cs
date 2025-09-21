public class Producto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string[] Tags { get; set; } = [];

        // FK
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public int GeneroId { get; set; }
        public Genero? Genero { get; set; }

        // Relación
        public ICollection<ProductoTalla> ProductoTallas { get; set; } = [];
        public ICollection<Item> Items { get; set; } = [];
        public ICollection<ProductoImagen> ProductoImagenes { get; set; } = [];
    }