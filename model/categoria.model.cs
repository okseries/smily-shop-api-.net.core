 public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;

        // Relación
        public ICollection<Producto> Productos { get; set; } = [];
    }