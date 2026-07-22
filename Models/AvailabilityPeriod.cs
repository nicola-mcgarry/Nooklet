using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class AvailabilityPeriod
{
    [JsonPropertyName("months")]
    public string Months { get; set; } = "";

    [JsonPropertyName("time")]
    public string Time { get; set; } = "";
}