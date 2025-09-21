 public class Role
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;

        // Relación
        public ICollection<Usuario> Usuarios { get; set; } = [];
    }