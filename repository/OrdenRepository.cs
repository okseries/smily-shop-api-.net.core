public interface IOrdenRepository
{
    Task<IEnumerable<OrdenDto>> GetAllAsync();
    Task<OrdenDto?> GetByIdAsync(int id);
    Task<IEnumerable<OrdenDto>> GetByUserIdAsync(int userId);
    Task<OrdenDto> CreateOrdenAsync(CreateOrdenDto createOrdenDto);
    Task<OrdenDto> UpdateEstadoAsync(int id, ActualizarEstadoDto actualizarEstadoDto);
    Task<bool> DeleteAsync(int id);
}