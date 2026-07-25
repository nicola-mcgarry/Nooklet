using System.Text.Json.Serialization;
namespace Nooklet.Models;

public class EventsModel : ACNH
{
    [JsonPropertyName("event")]
    public string? Name { get; set; } = "";

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("date")]
    public string? Date { get; set; }

}