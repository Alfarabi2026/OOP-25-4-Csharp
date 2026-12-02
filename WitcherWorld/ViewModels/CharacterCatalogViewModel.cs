namespace WitcherWorld.ViewModels;

public class CharacterCatalogViewModel
{
    public string? Search { get; set; }

    public string? Race { get; set; }

    public string? Affiliation { get; set; }

    public IReadOnlyList<CharacterCardViewModel> Characters { get; set; } = [];

    public IReadOnlyList<string> Races { get; set; } = [];

    public IReadOnlyList<string> Affiliations { get; set; } = [];
}