using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class VillagerNHDetails
{
    [JsonPropertyName("image_url")]
    public string ImageUrl { get; set; } = "";

    [JsonPropertyName("photo_url")]
    public string PhotoUrl { get; set; } = "";

    [JsonPropertyName("icon_url")] 
    public string IconUrl { get; set; } = "";

    [JsonPropertyName("quote")]
    public string Quote { get; set; } = "";

    [JsonPropertyName("sub-personality")]
    public string SubPersonality { get; set; } = "";

    [JsonPropertyName("catchphrase")]
    public string Catchphrase { get; set; } = "";

    [JsonPropertyName("clothing")]
    public string Clothing { get; set; } = "";

    [JsonPropertyName("clothing_variation")]
    public string ClothingVariation { get; set; } = "";

    [JsonPropertyName("fav_styles")]
    public List<string> FavouriteStyles { get; set; } = [];

    [JsonPropertyName("fav_colors")]
    public List<string> FavouriteColors { get; set; } = [];

    [JsonPropertyName("hobby")]
    public string Hobby { get; set; } = "";

    [JsonPropertyName("house_interior_url")]
    public string HouseInteriorUrl { get; set; } = "";

    [JsonPropertyName("house_exterior_url")]
    public string HouseExteriorUrl { get; set; } = "";

    [JsonPropertyName("house_wallpaper")]
    public string HouseWallpaper { get; set; } = "";

    [JsonPropertyName("house_flooring")]
    public string HouseFlooring { get; set; } = "";

    [JsonPropertyName("house_music")]
    public string HouseMusic { get; set; } = "";

    [JsonPropertyName("house_music_note")]
    public string HouseMusicNote { get; set; } = "";

    [JsonPropertyName("umbrella")]
    public string Umbrella { get; set; } = "";
}