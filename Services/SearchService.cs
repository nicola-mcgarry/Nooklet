using Nooklet.Models;

namespace Nooklet.Services;

public class SearchService
{
    private readonly CritterService _critterService;
    private readonly IslandLifeService _islandLifeService;
    private readonly MuseumService _museumService;
    private readonly DIYService _diyService;
    private readonly CatalogueService _catalogueService;

    public SearchService(
        CritterService critterService,
        IslandLifeService islandLifeService,
        MuseumService museumService,
        DIYService diyService,
        CatalogueService catalogueService)
    {
        _critterService = critterService;
        _islandLifeService = islandLifeService;
        _museumService = museumService;
        _diyService = diyService;
        _catalogueService = catalogueService;
    }

    public async Task<List<SearchResultItem>> SearchItemsAsync(
        string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return [];
        }

        var term = searchTerm.Trim();

        var fishTask = _critterService.GetAllFishAsync();
        var bugsTask = _critterService.GetAllBugsAsync();
        var seaCreaturesTask = _critterService.GetAllSeaCreaturesAsync();
        var villagersTask = _islandLifeService.GetVillagersAsync();
        var artworkTask = _museumService.GetArtWorkAsync();
        var recipesTask = _diyService.GetRecipesAsync();
        var photosTask = _catalogueService.GetPhotosAsync();

        await Task.WhenAll(
            fishTask,
            bugsTask,
            seaCreaturesTask,
            villagersTask,
            artworkTask,
            recipesTask,
            photosTask);

        var results = new List<SearchResultItem>();

        results.AddRange(
            fishTask.Result
                .Where(x => Matches(x.Name, term))
                .Select(x => new SearchResultItem
                {
                    Name = x.Name,
                    ImageUrl = x.ImageUrl,
                    Category = "Fish",
                    Route = "/critters?filter=fish",
                }));

        results.AddRange(
            bugsTask.Result
                .Where(x => Matches(x.Name, term))
                .Select(x => new SearchResultItem
                {
                    Name = x.Name,
                    ImageUrl = x.ImageUrl,
                    Category = "Bugs",
                    Route = "/critters?section=bugs"
                }));

        results.AddRange(
            seaCreaturesTask.Result
                .Where(x => Matches(x.Name, term))
                .Select(x => new SearchResultItem
                {
                    Name = x.Name,
                    ImageUrl = x.ImageUrl,
                    Category = "Sea Creatures",
                    Route = "/critters?section=sea-creatures"
                }));

        results.AddRange(
            villagersTask.Result
                .Where(x => Matches(x.Name, term))
                .Select(x => new SearchResultItem
                {
                    Name = x.Name,
                    ImageUrl = x.ImageUrl,
                    Category = "Villagers",
                    Route = "/island-life?section=villagers"
                }));

        results.AddRange(
            artworkTask.Result
                .Where(x =>
                    Matches(x.Name, term) ||
                    Matches(x.ArtName, term) ||
                    Matches(x.Author, term))
                .Select(x => new SearchResultItem
                {
                    Name = x.Name,
                    ImageUrl = x.RealInfo?.ImageUrl ?? "",
                    Category = "Artwork",
                    Route = "/museum?section=artwork"
                }));

        results.AddRange(
            photosTask.Result
                .Where(x =>
                    Matches(x.Name, term) ||
                    Matches(x.Name, term) ||
                    Matches(x.Category, term))
                .Select(x => new SearchResultItem
                {
                    Name = x.Name,
                    ImageUrl = x.Image_Url,
                    Category = "Photos",
                    Route = "/catalog?section=photos"
                }));

        results.AddRange(
            recipesTask.Result
                .Where(x => Matches(x.Name, term))
                .Select(x => new SearchResultItem
                {
                    Name = x.Name,
                    ImageUrl = x.ImageUrl,
                    Category = "DIY Recipes",
                    Route = "/diy?section=recipes"
                }));

        return results
            .OrderBy(x =>
                x.Name.StartsWith(
                    term,
                    StringComparison.OrdinalIgnoreCase)
                    ? 0
                    : 1)
            .ThenBy(x => x.Name)
            .ToList();
    }

    private static bool Matches(string? value, string term)
    {
        return !string.IsNullOrWhiteSpace(value) &&
               value.Contains(
                   term,
                   StringComparison.OrdinalIgnoreCase);
    }

    private readonly List<SearchItem> _searchItems =
[
    new()
    {
        Name = "Fish",
        Route = "/critters?filter=fish",
        Category = "Critters",
        Keywords = ["fish", "fishing", "river", "sea", "ocean"]
    },
    new()
    {
        Name = "Bugs",
        Route = "/critters?section=bugs",
        Category = "Critters",
        Keywords = ["bugs", "insects", "critters"]
    },
    new()
    {
        Name = "Sea Creatures",
        Route = "/critters?section=sea-creatures",
        Category = "Critters",
        Keywords = ["sea creatures", "diving", "ocean"]
    },
    new()
    {
        Name = "Artwork",
        Route = "/museum?section=artwork",
        Category = "Museum",
        Keywords = ["art", "paintings", "statues"]
    },
    new()
    {
        Name = "Furniture",
        Route = "/catalog?section=furniture",
        Category = "Catalog",
        Keywords = ["furniture", "items", "catalog"]
    },
    new()
    {
        Name = "Interior Items",
        Route = "/catalog?section=interior",
        Category = "Catalog",
        Keywords = ["interior", "rugs", "wallpaper", "flooring"]
    },
    new()
    {
        Name = "DIY Recipes",
        Route = "/diy?section=recipes",
        Category = "DIY",
        Keywords = ["diy", "recipes", "crafting"]
    },
    new()
    {
        Name = "Villagers",
        Route = "/island-life?section=villagers",
        Category = "Island Life",
        Keywords = ["villager", "villagers", "island life"]
    },
     new()
    {
        Name = "Photos",
        Route = "/catalog?section=photos",
        Category = "Catalog",
        Keywords = ["photo", "catalogue", "photos"]
    }
];

    public List<SearchItem> Search(string searchTerm, int limit = 5)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return [];
        }

        var term = searchTerm.Trim();

        return _searchItems
            .Where(item =>
                item.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                item.Category.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                item.Keywords.Any(keyword =>
                    keyword.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .Take(limit)
            .ToList();
    }
}