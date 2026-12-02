using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Interfaces.Strategies;

public interface IWeaponEffectivenessStrategy
{
    bool CanHandle(Weapon weapon);

    decimal CalculateDamage(Weapon weapon, Monster monster);
}
