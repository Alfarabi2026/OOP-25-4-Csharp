using Microsoft.EntityFrameworkCore;
using WitcherWorld.Application.Interfaces.Repositories;
using WitcherWorld.Domain.Entities;
using WitcherWorld.Infrastructure.Data;

namespace WitcherWorld.Infrastructure.Repositories;

public class MonsterRepository : IMonsterRepository
{
    private readonly WitcherWorldDbContext _context;

    public MonsterRepository(WitcherWorldDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Monster>> GetAllAsync()
    {
        return await _context.Monsters
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    public async Task<Monster?> GetByIdAsync(int id)
    {
        return await _context.Monsters
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
    }
}