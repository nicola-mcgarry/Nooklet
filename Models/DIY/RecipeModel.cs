using System.Text.Json.Serialization;
using Nooklet.Models;

namespace Nooklet.Models.DIY;

public class Recipe : ACNH
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = "";

    [JsonPropertyName("serial_id")]
    public int SerialId { get; set; }

    [JsonPropertyName("buy")]
    public List<BuyPrice> Buy { get; set; } = [];

    [JsonPropertyName("sell")]
    public int Sell { get; set; }

    [JsonPropertyName("recipes_to_unlock")]
    public int RecipesToUnlock { get; set; }

    [JsonPropertyName("availability")]
    public List<ItemAvailability>? Availability { get; set; } = [];

    [JsonPropertyName("materials")]
    public List<RecipeMaterial>? Materials { get; set; } = [];
}