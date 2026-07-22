using System.Net.Http.Json;
using Nooklet.Models.DIY;

namespace Nooklet.Services;

public class DIYService
{
    private readonly HttpClient _httpClient;

    public DIYService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Recipe>> GetRecipesAsync()
    {
        var recipes =
            await _httpClient.GetFromJsonAsync<List<Recipe>>(
                "nh/recipes");

        return recipes ?? [];
    }

}