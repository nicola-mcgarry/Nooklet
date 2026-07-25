using System.Net.Http.Json;
using Nooklet.Models;
using System.Net;

namespace Nooklet.Services;

public class CritterService
{
    private readonly HttpClient _httpClient;

    public CritterService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Fish>> GetAllFishAsync()
    {
        var fish =
            await _httpClient.GetFromJsonAsync<List<Fish>>(
                "nh/fish");

        return fish ?? [];
    }

    public async Task<List<Bugs>> GetAllBugsAsync()
    {
        var Bug =
            await _httpClient.GetFromJsonAsync<List<Bugs>>(
                "nh/bugs");

        return Bug ?? [];
    }

    public async Task<List<SeaCreatures>> GetAllSeaCreaturesAsync()
    {
        var SeaCreatures =
            await _httpClient.GetFromJsonAsync<List<SeaCreatures>>(
                "nh/sea");

        return SeaCreatures ?? [];
    }

    public async Task<Fish?> GetFishAsync(string fishName)
    {
        if (string.IsNullOrWhiteSpace(fishName))
        {
            return null;
        }

        var encodedName = Uri.EscapeDataString(fishName);

        try
        {
            return await _httpClient.GetFromJsonAsync<Fish>(
                $"nh/fish/{encodedName}");
        }
        catch (HttpRequestException exception)
            when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }
}