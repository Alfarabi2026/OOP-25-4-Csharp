using WitcherWorld.Domain.Entities;

namespace WitcherWorld.ViewModels;

public class WeaponCalculatorViewModel
{
    public IReadOnlyList<Weapon> Weapons { get; set; }
        = new List<Weapon>();

    public IReadOnlyList<Monster> Monsters { get; set; }
        = new List<Monster>();

    public int? SelectedWeaponId { get; set; }

    public int? SelectedMonsterId { get; set; }

    public decimal? CalculatedDamage { get; set; }
}