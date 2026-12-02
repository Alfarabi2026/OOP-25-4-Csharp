using WitcherWorld.Application.Factories;
using WitcherWorld.Application.Interfaces.Strategies;
using WitcherWorld.Application.Services;
using WitcherWorld.Application.Strategies;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Tests;

public class UnitTest1
{
    [Theory]
    [InlineData("Серебряное", 100, 150)]
    [InlineData("Стальное", 100, 100)]
    [InlineData("Деревянное", 100, 100)]
    public void CalculateDamage_ShouldReturnCorrectDamage(
        string weaponType,
        int baseDamage,
        decimal expectedDamage)
    {
        IEnumerable<IWeaponEffectivenessStrategy> strategies =
        [
            new SilverWeaponStrategy(),
            new SteelWeaponStrategy(),
            new DefaultWeaponStrategy()
        ];

        var factory = new WeaponEffectivenessStrategyFactory(strategies);

        var service = new WeaponEffectivenessService(factory);

        var weapon = new Weapon
        {
            Name = "Тестовое оружие",
            WeaponType = weaponType,
            Damage = baseDamage
        };

        var monster = new Monster
        {
            Name = "Тестовый монстр"
        };

        var actualDamage = service.CalculateDamage(weapon, monster);

        Assert.Equal(expectedDamage, actualDamage);
    }
}
