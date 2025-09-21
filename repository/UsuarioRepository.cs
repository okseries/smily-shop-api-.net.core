public interface IUsuarioRepository
{
    Task AddAsync(Usuario usuario);
    Task<LoginResponse> GetByEmailAndPasswordAsync(LoginRequest loginRequest);
}
