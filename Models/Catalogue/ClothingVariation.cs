using System.Text.Json.Serialization;

namespace Nooklet.Models.Catalogue;

public class ClothingVariation
{
    [JsonPropertyName("variation")]
    public string? Variation { get; set; }

    [JsonPropertyName("image_url")]
    public string ImageUrl { get; set; } = "";

    [JsonPropertyName("colors")]
    public List<string> Colors { get; set; } = [];
}