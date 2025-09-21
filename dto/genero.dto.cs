public class GeneroDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
    }

    public class CreateGeneroDto
    {
        public string Nombre { get; set; } = null!;
    }