public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    // FK
    public int RoleId { get; set; }
    public Role? Role { get; set; }

    // Relación
    public ICollection<Orden> Ordenes { get; set; } = [];
}


