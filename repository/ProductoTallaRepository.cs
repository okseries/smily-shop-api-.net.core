public interface IProductoTallaRepository
{
    Task<IEnumerable<ProductoTalla>> GetAllAsync();
    Task<ProductoTalla> GetByIdAsync(int id);
}