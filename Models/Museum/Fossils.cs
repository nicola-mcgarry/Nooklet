using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class Fossils : ACNH
{
    [JsonPropertyName("fossil_group")]
    public string FossilGroup { get; set; } = "";

    [JsonPropertyName("interactable")]
    public bool Interactable { get; set; }

    [JsonPropertyName("colors")]
    public List<string> Colors { get; set; } = [];

    [JsonPropertyName("sell")]
    public int Sell { get; set; }

    [JsonPropertyName("hha_case")]
    public int HaaBase { get; set; }

    [JsonPropertyName("width")]
    public double? Width { get; set; }

    [JsonPropertyName("length")]
    public double? Length { get; set; }
}