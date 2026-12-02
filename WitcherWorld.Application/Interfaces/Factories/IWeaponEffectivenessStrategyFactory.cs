using WitcherWorld.Application.Interfaces.Strategies;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Interfaces.Factories;

public interface IWeaponEffectivenessStrategyFactory
{
    IWeaponEffectivenessStrategy Create(Weapon weapon);
}
