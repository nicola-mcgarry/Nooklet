using System.Net.Http.Json;
using Nooklet.Models;
namespace Nooklet.Services;

public class CritterService
{
    private readonly HttpClient _httpClient;

    public CritterService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Fish>> GetFishAsync()
    {
        var fish =
            await _httpClient.GetFromJsonAsync<List<Fish>>(
                "nh/fish");

        return fish ?? [];
    }

    public async Task<List<Bugs>> GetBugsAsync()
    {
        var Bug =
            await _httpClient.GetFromJsonAsync<List<Bugs>>(
                "nh/bugs");

        return Bug ?? [];
    }

    public async Task<List<SeaCreatures>> GetSeaCreaturesAsync()
    {
        var SeaCreatures =
            await _httpClient.GetFromJsonAsync<List<SeaCreatures>>(
                "nh/sea");

        return SeaCreatures ?? [];
    }
}