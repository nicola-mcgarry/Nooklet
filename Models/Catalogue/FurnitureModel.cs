using System.Text.Json.Serialization;
using System.Text.Json;
using Nooklet.Models.Catalogue;
using Nooklet.Models;

namespace Nooklet.Models;

public class FurnitureModel : ACNH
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

    [JsonPropertyName("lucky")]
    public bool Lucky { get; set; }

    [JsonPropertyName("lucky_season")]
    public string LuckySeason { get; set; } = "";

    [JsonPropertyName("buy")]
    public List<BuyPrice> Buy { get; set; } = [];

    [JsonPropertyName("variation_total")]
    public int VariationTotal { get; set; }

    [JsonPropertyName("pattern_total")]
    public int PatternTotal { get; set; }

    [JsonPropertyName("customizable")]
    public bool Customizable { get; set; }

    [JsonPropertyName("custom_kits")]
    public int CustomKits { get; set; }

    [JsonPropertyName("custom_kit_type")]
    public string CustomKitType { get; set; } = "";

    [JsonPropertyName("custom_body_part")]
    public string CustomBodyPart { get; set; } = "";

    [JsonPropertyName("custom_pattern_part")]
    public string CustomPatternPart { get; set; } = "";

    [JsonPropertyName("grid_width")]
    public JsonElement GridWidth { get; set; }

    [JsonPropertyName("grid_length")]
    public JsonElement GridLength { get; set; }

    [JsonPropertyName("height")]
    public JsonElement Height { get; set; }

    [JsonPropertyName("door_decor")]
    public bool DoorDecor { get; set; }

    [JsonPropertyName("version_added")]
    public string VersionAdded { get; set; } = "";

    [JsonPropertyName("unlocked")]
    public bool Unlocked { get; set; }

    [JsonPropertyName("functions")]
    public List<string> Functions { get; set; } = [];

    [JsonPropertyName("availability")]
    public List<ItemAvailability> Availability { get; set; } = [];

    [JsonPropertyName("variations")]
    public List<ItemVariation> Variations { get; set; } = [];

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = "";

    [JsonIgnore]
    public string Image_Url =>
       Variations.FirstOrDefault()?.ImageUrl ?? "";
}