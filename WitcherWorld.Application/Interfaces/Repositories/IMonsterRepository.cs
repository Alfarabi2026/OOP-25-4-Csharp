using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Interfaces.Repositories;

public interface IMonsterRepository
{
    Task<IReadOnlyList<Monster>> GetAllAsync();

    Task<Monster?> GetByIdAsync(int id);
}