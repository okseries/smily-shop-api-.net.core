
using Microsoft.EntityFrameworkCore;

public class ItemRepository : IItemRepository
{
    private readonly AppDbContext _context;

    public ItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task AddAsync(Item item)
    {
        _context.Items.Add(item);
        return _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        return await _context.Items.ToListAsync();
    }

    public async Task<Item> GetByIdAsync(int id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item == null)
        {
            throw new InvalidOperationException($"Item with id {id} not found.");
        }
        return item;
    }
}