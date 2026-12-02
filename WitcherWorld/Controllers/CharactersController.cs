using Microsoft.AspNetCore.Mvc;
using WitcherWorld.Application.Interfaces.Services;
using WitcherWorld.ViewModels;

namespace WitcherWorld.Controllers;

public class CharactersController : Controller
{
    private readonly ICharacterService _characterService;

    public CharactersController(ICharacterService characterService)
    {
        _characterService = characterService;
    }

    public async Task<IActionResult> Index(
        string? search,
        string? race,
        string? affiliation)
    {
        var allCharacters = await _characterService.GetAllAsync();

        var characters = await _characterService.GetFilteredAsync(
            search,
            race,
            affiliation);

        var model = new CharacterCatalogViewModel
        {
            Search = search,
            Race = race,
            Affiliation = affiliation,

            Races = allCharacters
                .Where(c => !string.IsNullOrWhiteSpace(c.Race))
                .Select(c => c.Race!)
                .Distinct()
                .OrderBy(r => r)
                .ToList(),

            Affiliations = allCharacters
                .Where(c => !string.IsNullOrWhiteSpace(c.Affiliation))
                .Select(c => c.Affiliation!)
                .Distinct()
                .OrderBy(a => a)
                .ToList(),

            Characters = characters.Select(character =>
                new CharacterCardViewModel
                {
                    Id = character.Id,
                    Name = character.Name,
                    Title = character.Title,
                    Description = character.Description,
                    ImageUrl = character.ImageUrl
                }).ToList()
        };


        return View(model);
    }
    public async Task<IActionResult> Details(int id)
    {
        var character = await _characterService.GetByIdAsync(id);

        if (character == null)
        {
            return NotFound();
        }

        var model = new CharacterDetailsViewModel
        {
            Id = character.Id,
            Name = character.Name,
            Title = character.Title,
            Description = character.Description,
            Biography = character.Biography,
            ImageUrl = character.ImageUrl,
            Gender = character.Gender,
            Race = character.Race,
            Affiliation = character.Affiliation,
            IsPlayable = character.IsPlayable
        };

        return View(model);
    }
}