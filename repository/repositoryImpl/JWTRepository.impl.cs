
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class JWTRepository : IJWTRepository
{
    private readonly IConfiguration _configuration;

    public JWTRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(Usuario usuario)
    {
        // 1️⃣ Obtener la clave secreta desde appsettings.json
        var secretKey = _configuration["Jwt:SecretKey"];
        if (string.IsNullOrEmpty(secretKey))
        {
            throw new InvalidOperationException("JWT secret key is not configured.");
        }
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

        // 2️⃣ Claims (información del usuario que irá en el token)
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, usuario.Nombre),
            new Claim("role", usuario.Role?.Nombre ?? "")
        };

        // 3️⃣ Credenciales
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 4️⃣ Token
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(4), // duración
            signingCredentials: creds
        );

        // 5️⃣ Retornar token como string
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

