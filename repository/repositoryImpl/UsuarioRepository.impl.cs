using Microsoft.EntityFrameworkCore;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly IJWTRepository _jwtRepository;
    private readonly AppDbContext _context;



    public UsuarioRepository(AppDbContext context, IJWTRepository jwtRepository)
    {
        _context = context;
        _jwtRepository = jwtRepository;
    }

    public async Task AddAsync(Usuario usuario)
    {
        // Asignar rol por defecto (2 = Cliente/Usuario) si no se especificó
        if (usuario.RoleId == 0)
        {
            usuario.RoleId = 2;
        }
        
        // Encriptar la contraseña
        usuario.Password = BCrypt.Net.BCrypt.HashPassword(usuario.Password);
        
        // Agregar usuario a la base de datos
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }
public async Task<LoginResponse> GetByEmailAndPasswordAsync(LoginRequest loginRequest)
{
    var usuario = await _context.Usuarios
        .Include(u => u.Role) // si tienes navegación Role
        .FirstOrDefaultAsync(u => u.Correo == loginRequest.Correo);

    if (usuario == null)
        throw new InvalidOperationException("Correo o contraseña incorrectos.");

    // Comparar contraseña ingresada con la almacenada
    var isPasswordValid = BCrypt.Net.BCrypt.Verify(loginRequest.Password, usuario.Password);

    if (!isPasswordValid)
        throw new InvalidOperationException("Correo o contraseña incorrectos.");

    // Generar JWT
    var token = _jwtRepository.GenerateToken(usuario);

    return new LoginResponse
    {
        Token = token,
        Usuario = new UsuarioDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Telefono = usuario.Telefono,
            Correo = usuario.Correo,
            Direccion = usuario.Direccion,
            RoleId = usuario.RoleId,
            RoleNombre = usuario.Role?.Nombre ?? "",
            CreatedAt = usuario.CreatedAt
        }
    };
}

}



