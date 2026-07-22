using System.Text.Json.Serialization;
namespace Nooklet.Models;

public class Events : ACNH
{
    [JsonPropertyName("event")]
    public string Event { get; set; } = "";

    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("date")]
    public DateOnly Date { get; set; }

}