public interface IGeneroRepository
{
    Task<IEnumerable<Genero>> GetAllAsync();
    Task<Genero> GetByIdAsync(int id);
}