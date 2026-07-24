using System.Net.Http.Json;
using Nooklet.Models.DIY;
using System.Text.Json;


namespace Nooklet.Services;

public class DIYService
{
    private readonly HttpClient _httpClient;
    private readonly IWebHostEnvironment _environment;

    public DIYService(
    HttpClient httpClient,
    IWebHostEnvironment environment)
    {
        _httpClient = httpClient;
        _environment = environment;
    }

    public async Task<List<Recipe>> GetRecipesAsync()
    {
        var recipes =
            await _httpClient.GetFromJsonAsync<List<Recipe>>(
                "nh/recipes");

        return recipes ?? [];
    }
    public async Task<List<RecipeCategoryMap>> GetRecipeCategoriesAsync()
    {
        var filePath = Path.Combine(
            _environment.WebRootPath,
            "data",
            "recipe-categories-table.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"Recipe category file was not found at: {filePath}");
        }

        var json = await File.ReadAllTextAsync(filePath);

        var categories = JsonSerializer.Deserialize<List<RecipeCategoryMap>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return categories ?? [];
    }

}