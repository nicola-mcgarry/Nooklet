using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class HemisphereAvailability
{
    [JsonPropertyName("availability_array")]
    public List<AvailabilityPeriod> AvailabilityArray { get; set; } = [];

    [JsonPropertyName("times_by_month")]
    public Dictionary<string, string> TimesByMonth { get; set; } = [];

    [JsonPropertyName("months")]
    public string Months { get; set; } = "";

    [JsonPropertyName("months_array")]
    public List<int> MonthsArray { get; set; } = [];
}