using WitcherWorld.Application.Interfaces.Factories;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Services;

public class WeaponEffectivenessService
{
    private readonly IWeaponEffectivenessStrategyFactory _factory;

    public WeaponEffectivenessService(
        IWeaponEffectivenessStrategyFactory factory)
    {
        _factory = factory;
    }

    public decimal CalculateDamage(Weapon weapon, Monster monster)
    {
        var strategy = _factory.Create(weapon);

        return strategy.CalculateDamage(weapon, monster);
    }
}
