using Microsoft.AspNetCore.Mvc;
using WitcherWorld.Application.Interfaces.Services;
using WitcherWorld.ViewModels;

namespace WitcherWorld.Controllers;

public class WeaponCalculatorController : Controller
{
    private readonly IWeaponService _weaponService;

    public WeaponCalculatorController(IWeaponService weaponService)
    {
        _weaponService = weaponService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new WeaponCalculatorViewModel
        {
            Weapons = await _weaponService.GetAllWeaponsAsync(),
            Monsters = await _weaponService.GetAllMonstersAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(WeaponCalculatorViewModel model)
    {
        model.Weapons = await _weaponService.GetAllWeaponsAsync();
        model.Monsters = await _weaponService.GetAllMonstersAsync();

        if (!model.SelectedWeaponId.HasValue ||
            !model.SelectedMonsterId.HasValue)
        {
            ModelState.AddModelError(
                string.Empty,
                "Выберите оружие и монстра.");

            return View(model);
        }

        var damage = await _weaponService.CalculateDamageAsync(
            model.SelectedWeaponId.Value,
            model.SelectedMonsterId.Value);

        if (damage == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Оружие или монстр не найдены.");

            return View(model);
        }

        model.CalculatedDamage = damage;

        return View(model);
    }
}
