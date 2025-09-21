using Microsoft.EntityFrameworkCore;

public class RoleRepository : IRoleRepository
{private readonly AppDbContext _context;

    public RoleRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        return await _context.Roles.ToListAsync();
    }

    public async Task<Role> GetByIdAsync(int id)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role == null)
        {
            throw new InvalidOperationException($"Role with id {id} not found.");
        }
        return role;
    }
    }
