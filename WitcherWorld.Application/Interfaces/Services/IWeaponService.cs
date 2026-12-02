using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Interfaces.Services;

public interface IWeaponService
{
    Task<IReadOnlyList<Weapon>> GetAllWeaponsAsync();

    Task<IReadOnlyList<Monster>> GetAllMonstersAsync();

    Task<decimal?> CalculateDamageAsync(int weaponId, int monsterId);
}