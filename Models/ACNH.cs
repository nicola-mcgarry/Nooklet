using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class ACNH
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("number")]
    public int Number { get; set; }

    [JsonPropertyName("image_url")]
    public string ImageUrl { get; set; } = "";

    [JsonPropertyName("render_url")]
    public string RenderUrl { get; set; } = "";

    [JsonPropertyName("url")]
    public string Url { get; set; } = "";

    [JsonPropertyName("sell_nook")]
    public int SellNook { get; set; }

    [JsonPropertyName("sell")]
    public int Sell { get; set; }

    [JsonPropertyName("north")]
    public HemisphereAvailability? North { get; set; }

    [JsonPropertyName("south")]
    public HemisphereAvailability? South { get; set; }

    [JsonPropertyName("catchphrases")]
    public List<string> Catchphrases { get; set; } = [];
}