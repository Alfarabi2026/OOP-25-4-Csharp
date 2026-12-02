using WitcherWorld.Application.Interfaces.Strategies;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Strategies;

public class DefaultWeaponStrategy : IWeaponEffectivenessStrategy
{
    public bool CanHandle(Weapon weapon)
    {
        return true;
    }

    public decimal CalculateDamage(Weapon weapon, Monster monster)
    {
        return weapon.Damage;
    }
}