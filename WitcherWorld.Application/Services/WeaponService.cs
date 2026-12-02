using WitcherWorld.Application.Interfaces.Repositories;
using WitcherWorld.Application.Interfaces.Services;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Services;

public class WeaponService : IWeaponService
{
    private readonly IWeaponRepository _weaponRepository;
    private readonly IMonsterRepository _monsterRepository;
    private readonly WeaponEffectivenessService _effectivenessService;

    public WeaponService(
        IWeaponRepository weaponRepository,
        IMonsterRepository monsterRepository,
        WeaponEffectivenessService effectivenessService)
    {
        _weaponRepository = weaponRepository;
        _monsterRepository = monsterRepository;
        _effectivenessService = effectivenessService;
    }

    public async Task<IReadOnlyList<Weapon>> GetAllWeaponsAsync()
    {
        return await _weaponRepository.GetAllAsync();
    }

    public async Task<IReadOnlyList<Monster>> GetAllMonstersAsync()
    {
        return await _monsterRepository.GetAllAsync();
    }

    public async Task<decimal?> CalculateDamageAsync(
        int weaponId,
        int monsterId)
    {
        var weapon = await _weaponRepository.GetByIdAsync(weaponId);
        var monster = await _monsterRepository.GetByIdAsync(monsterId);

        if (weapon == null || monster == null)
        {
            return null;
        }

        return _effectivenessService.CalculateDamage(weapon, monster);
    }
}