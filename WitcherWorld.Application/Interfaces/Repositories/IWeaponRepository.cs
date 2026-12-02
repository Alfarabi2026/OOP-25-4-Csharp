using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Interfaces.Repositories;

public interface IWeaponRepository
{
    Task<IReadOnlyList<Weapon>> GetAllAsync();

    Task<Weapon?> GetByIdAsync(int id);
}