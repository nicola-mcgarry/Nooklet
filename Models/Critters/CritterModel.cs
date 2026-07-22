using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class Critter : ACNH
{
    [JsonPropertyName("location")]
    public string Location { get; set; } = "";

    [JsonPropertyName("rarity")]
    public string Rarity { get; set; } = "";

    [JsonPropertyName("shadow_size")]
    public string ShadowSize { get; set; } = "";

    [JsonPropertyName("tank_width")]
    public double TankWidth { get; set; }

    [JsonPropertyName("tank_length")]
    public double TankLength { get; set; }

    [JsonPropertyName("total_catch")]
    public int TotalCatch { get; set; }

}