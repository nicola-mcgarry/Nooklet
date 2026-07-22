using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class Villager : ACNH
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("alt_name")]
    public string AltName { get; set; } = "";

    [JsonPropertyName("text_color")]
    public string TextColor { get; set; } = "";

    [JsonPropertyName("species")]
    public string Species { get; set; } = "";

    [JsonPropertyName("personality")]
    public string Personality { get; set; } = "";

    [JsonPropertyName("gender")]
    public string Gender { get; set; } = "";

    [JsonPropertyName("birthday_month")]
    public string BirthdayMonth { get; set; } = "";

    [JsonPropertyName("birthday_day")]
    public string BirthdayDay { get; set; } = "";

    [JsonPropertyName("sign")]
    public string Sign { get; set; } = "";

    [JsonPropertyName("quote")]
    public string Quote { get; set; } = "";

    [JsonPropertyName("phrase")]
    public string Phrase { get; set; } = "";

    [JsonPropertyName("clothing")]
    public string Clothing { get; set; } = "";

    [JsonPropertyName("islander")]
    public bool Islander { get; set; }

    [JsonPropertyName("debut")]
    public string Debut { get; set; } = "";

    [JsonPropertyName("appearances")]
    public List<string> Appearances { get; set; } = [];

    [JsonPropertyName("nh_details")]
    public VillagerNHDetails? NhDetails { get; set; }
}