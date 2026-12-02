using WitcherWorld.Application.Interfaces.Strategies;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Strategies;

public class SteelWeaponStrategy : IWeaponEffectivenessStrategy
{
    public bool CanHandle(Weapon weapon)
    {
        return weapon.WeaponType != null &&
               weapon.WeaponType.Contains(
                   "сталь",
                   StringComparison.OrdinalIgnoreCase);
    }

    public decimal CalculateDamage(Weapon weapon, Monster monster)
    {
        return weapon.Damage;
    }
}