using System.Net.Http.Json;
using Nooklet.Models;
namespace Nooklet.Services;

public class IslandLifeService
{
    private readonly HttpClient _httpClient;

    public IslandLifeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Villager>> GetVillagersAsync()
    {
        var villagers =
            await _httpClient.GetFromJsonAsync<List<Villager>>(
                "villagers?game=nh");

        return villagers ?? [];
    }

}