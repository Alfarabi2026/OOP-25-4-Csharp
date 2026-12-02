
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Interfaces.Repositories;

public interface ICharacterRepository
{
    Task<IReadOnlyList<Character>> GetAllAsync();
    Task<Character?> GetByIdAsync(int id);

    Task<IReadOnlyList<Character>> GetFilteredAsync(
        string? search,
        string? race,
        string? affiliation);
}
