public interface IProductoRepository
{
    Task<IEnumerable<ProductoDto>> GetAllProductosAsync();
    Task<IEnumerable<ProductoDto>> GetAllProductosByGeneroAsync(int generoId);
    Task<IEnumerable<ProductoDto>> GetAllProductosByCategoriaAsync(int categoriaId);
    Task<ProductoDto?> GetProductoByIdAsync(int id);
    Task<ProductoDto> CreateProductoAsync(CreateProductoDto dto);
}
