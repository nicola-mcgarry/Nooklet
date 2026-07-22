using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class BuyPrice
{
    [JsonPropertyName("price")]
    public int? Price { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "";
}