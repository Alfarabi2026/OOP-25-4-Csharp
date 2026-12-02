using Microsoft.EntityFrameworkCore;
using WitcherWorld.Application.Interfaces.Repositories;
using WitcherWorld.Domain.Entities;
using WitcherWorld.Infrastructure.Data;

namespace WitcherWorld.Infrastructure.Repositories;

public class CharacterRepository : ICharacterRepository
{
    private readonly WitcherWorldDbContext _context;

    public CharacterRepository(WitcherWorldDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Character>> GetAllAsync()
    {
        return await _context.Characters
            .AsNoTracking()
            .OrderBy(character => character.Id)
            .ToListAsync();
    }

    public async Task<Character?> GetByIdAsync(int id)
    {
        return await _context.Characters
            .AsNoTracking()
            .FirstOrDefaultAsync(character => character.Id == id);
    }
    public async Task<IReadOnlyList<Character>> GetFilteredAsync(
        string? search,
        string? race,
        string? affiliation)
    {
        var query = _context.Characters.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(character =>
                EF.Functions.ILike(character.Name, $"%{search.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(race))
        {
            query = query.Where(character =>
                character.Race == race);
        }

        if (!string.IsNullOrWhiteSpace(affiliation))
        {
            query = query.Where(character =>
                character.Affiliation == affiliation);
        }

        return await query
            .OrderBy(character => character.Id)
            .ToListAsync();
    }
}
