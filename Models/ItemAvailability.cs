using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class ItemAvailability
{
    [JsonPropertyName("from")]
    public string From { get; set; } = "";

    [JsonPropertyName("note")]
    public string Note { get; set; } = "";

    
}