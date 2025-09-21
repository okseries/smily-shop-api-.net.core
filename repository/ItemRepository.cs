public interface IItemRepository
{
    Task<IEnumerable<Item>> GetAllAsync();
    Task<Item> GetByIdAsync(int id);
    Task AddAsync(Item item);
}