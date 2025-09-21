 public class CategoriaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
    }

    public class CreateCategoriaDto
    {
        public string Nombre { get; set; } = null!;
    }
