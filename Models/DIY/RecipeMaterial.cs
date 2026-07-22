using System.Text.Json.Serialization;

namespace Nooklet.Models.DIY;

public class RecipeMaterial
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("count")]
    public int Count { get; set; }
}