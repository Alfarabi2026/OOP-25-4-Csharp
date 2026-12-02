using Microsoft.EntityFrameworkCore;
using WitcherWorld.Application.Interfaces.Repositories;
using WitcherWorld.Domain.Entities;
using WitcherWorld.Infrastructure.Data;

namespace WitcherWorld.Infrastructure.Repositories;

public class WeaponRepository : IWeaponRepository
{
    private readonly WitcherWorldDbContext _context;

    public WeaponRepository(WitcherWorldDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Weapon>> GetAllAsync()
    {
        return await _context.Weapons
            .AsNoTracking()
            .OrderBy(w => w.Name)
            .ToListAsync();
    }

    public async Task<Weapon?> GetByIdAsync(int id)
    {
        return await _context.Weapons
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == id);
    }
}