using System.Net.Http.Json;
using Nooklet.Models;
using Nooklet.Models.IslandLife;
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

    public async Task<List<EventsModel>> GetAllEventsAsync()
    {
        var events =
            await _httpClient.GetFromJsonAsync<List<EventsModel>>(
                "nh/events");

        return events ?? [];
    }

     public async Task<List<GyroidsModel>> GetAllGyroidsAsync()
    {
        var gyroids =
            await _httpClient.GetFromJsonAsync<List<GyroidsModel>>(
                "nh/gyroids");

        return gyroids ?? [];
    }

}