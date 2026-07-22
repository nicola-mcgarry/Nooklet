using System.Text.Json.Serialization;
using System.Net.Http.Json;
using Nooklet.Models;
using Nooklet.Models.Catalogue;
namespace Nooklet.Services;

public class CatalogueService
{
    private readonly HttpClient _httpClient;

    public CatalogueService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ClothingModel>> GetClothingAsync()
    {
        var Clothing =
            await _httpClient.GetFromJsonAsync<List<ClothingModel>>(
                "nh/clothing");

        return Clothing ?? [];
    }

    public async Task<List<FurnitureModel>> GetFurnitureAsync()
    {
        var Furniture =
            await _httpClient.GetFromJsonAsync<List<FurnitureModel>>(
                "/nh/furniture");

        return Furniture ?? [];
    }

    public async Task<List<InteriorModel>> GetInteriorAsync()
    {
        var Interior =
            await _httpClient.GetFromJsonAsync<List<InteriorModel>>(
                "/nh/interior");

        return Interior ?? [];
    }

     public async Task<List<ToolsModel>> GetToolsAsync()
    {
        var tools =
            await _httpClient.GetFromJsonAsync<List<ToolsModel>>(
                "/nh/tools");

        return tools ?? [];
    }

    public async Task<List<MiscModel>> GetMiscAsync()
    {
        var misc =
            await _httpClient.GetFromJsonAsync<List<MiscModel>>(
                "/nh/items");

        return misc ?? [];
    }

    public async Task<List<PhotosModel>> GetPhotosAsync()
    {
        var misc =
            await _httpClient.GetFromJsonAsync<List<PhotosModel>>(
                "/nh/photos");

        return misc ?? [];
    }
}
