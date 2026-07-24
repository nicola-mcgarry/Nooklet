using System.Text.Json.Serialization;

namespace Nooklet.Models.Museum;

public class Art : ACNH
{
    [JsonPropertyName("art_name")]
    public string ArtName { get; set; } = "";

    [JsonPropertyName("art_type")]
    public string ArtType { get; set; } = "";

    [JsonPropertyName("has_fake")]
    public bool HasFake { get; set; }

    [JsonPropertyName("author")]
    public string Author { get; set; } = "";

    [JsonPropertyName("year")]
    public string Year { get; set; } = "";

    [JsonPropertyName("art_style")]
    public string ArtStyle { get; set; } = "";

    [JsonPropertyName("availability")]
    public string Availability { get; set; } = "";

    [JsonPropertyName("buy")]
    public int Buy { get; set; }

    [JsonPropertyName("real_info")]
    public ArtworkInfo? RealInfo { get; set; }

    [JsonPropertyName("fake_info")]
    public ArtworkInfo? FakeInfo { get; set; }
}