using WitcherWorld.Application.Interfaces.Strategies;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Strategies;

public class SilverWeaponStrategy : IWeaponEffectivenessStrategy
{
    public bool CanHandle(Weapon weapon)
    {
        return weapon.WeaponType != null &&
               weapon.WeaponType.Contains(
                   "серебр",
                   StringComparison.OrdinalIgnoreCase);
    }

    public decimal CalculateDamage(Weapon weapon, Monster monster)
    {
        return weapon.Damage * 1.5m;
    }
}