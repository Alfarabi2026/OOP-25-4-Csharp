using WitcherWorld.Application.Interfaces.Factories;
using WitcherWorld.Application.Interfaces.Strategies;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Factories;

public class WeaponEffectivenessStrategyFactory
    : IWeaponEffectivenessStrategyFactory
{
    private readonly IEnumerable<IWeaponEffectivenessStrategy> _strategies;

    public WeaponEffectivenessStrategyFactory(
        IEnumerable<IWeaponEffectivenessStrategy> strategies)
    {
        _strategies = strategies;
    }

    public IWeaponEffectivenessStrategy Create(Weapon weapon)
    {
        var strategy = _strategies.FirstOrDefault(
            s => s.CanHandle(weapon));

        if (strategy == null)
        {
            throw new InvalidOperationException(
                "Подходящая стратегия расчёта урона не найдена.");
        }

        return strategy;
    }
}
