using Microsoft.EntityFrameworkCore;

public class GeneroRepository : IGeneroRepository
{
    private readonly AppDbContext _context;

    public GeneroRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Genero>> GetAllAsync()
    {
        return await _context.Generos.ToListAsync();
    }

    public async Task<Genero> GetByIdAsync(int id)
    {
        var genero = await _context.Generos.FindAsync(id);
        if (genero == null)
        {
            throw new InvalidOperationException($"Genero with id {id} not found.");
        }
        return genero;
    }
}