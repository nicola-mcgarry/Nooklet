using System.Text.Json.Serialization;
namespace Nooklet.Models.Catalogue;
using System.Text.Json;

public class InteriorModel : ACNH
{
    [JsonPropertyName("category")]
    public string Category { get; set; } = "";

    [JsonPropertyName("item_series")]
    public string ItemSeries { get; set; } = "";

    [JsonPropertyName("item_set")]
    public string ItemSet { get; set; } = "";

    [JsonPropertyName("themes")]
    public List<string> Themes { get; set; } = [];

    [JsonPropertyName("hha_category")]
    public string HhaCategory { get; set; } = "";

    [JsonPropertyName("hha_base")]
    public int HhaBase { get; set; }

    [JsonPropertyName("tag")]
    public string Tag { get; set; } = "";

    [JsonPropertyName("version_added")]
    public string VersionAdded { get; set; } = "";

    [JsonPropertyName("unlocked")]
    public bool Unlocked { get; set; }

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = "";

    [JsonPropertyName("grid_width")]
    public JsonElement GridWidth { get; set; }

    [JsonPropertyName("grid_length")]
    public JsonElement GridLength { get; set; }

    [JsonPropertyName("colors")]
    public List<string> Colors { get; set; } = [];

    [JsonPropertyName("availability")]
    public List<ItemAvailability> Availability { get; set; } = [];

    [JsonPropertyName("buy")]
    public List<BuyPrice> Buy { get; set; } = [];
}