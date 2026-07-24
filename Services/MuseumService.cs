using System.Net.Http.Json;
using Nooklet.Models.Museum;
namespace Nooklet.Services;

public class MuseumService
{
    private readonly HttpClient _httpClient;

    public MuseumService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Fossils>> GetFossilsAsync()
    {
        var Fossils =
            await _httpClient.GetFromJsonAsync<List<Fossils>>(
                "nh/fossils/individuals");

        return Fossils ?? [];
    }

    public async Task<List<Art>> GetArtWorkAsync()
    {
        var NH_ArtWork =
            await _httpClient.GetFromJsonAsync<List<Art>>(
                "nh/art");

        return NH_ArtWork ?? [];
    }
}