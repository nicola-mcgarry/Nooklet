using System.Text.Json;
using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class ItemVariation
{
    [JsonPropertyName("variation")]
    public string Variation { get; set; } = "";

    [JsonPropertyName("image_url")]
    public string ImageUrl { get; set; } = "";

    [JsonPropertyName("colors")]
    public List<string> Colors { get; set; } = [];

    [JsonPropertyName("pattern")]
    public string Pattern { get; set; } = "";
}