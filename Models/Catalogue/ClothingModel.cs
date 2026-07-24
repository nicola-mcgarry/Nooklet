using System.Text.Json.Serialization;
using Nooklet.Models;

namespace Nooklet.Models.Catalogue;

public class ClothingModel : ACNH
{
    [JsonPropertyName("category")]
    public string Category { get; set; } = "";

    [JsonPropertyName("variation_total")]
    public int VariationTotal { get; set; }

    [JsonPropertyName("vill_equip")]
    public bool CanVillagerEquip { get; set; }

    [JsonPropertyName("seasonality")]
    public string Seasonality { get; set; } = "";

    [JsonPropertyName("version_added")]
    public string VersionAdded { get; set; } = "";

    [JsonPropertyName("unlocked")]
    public bool Unlocked { get; set; }

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = "";

    [JsonPropertyName("label_themes")]
    public List<string> LabelThemes { get; set; } = [];

    [JsonPropertyName("styles")]
    public List<string> Styles { get; set; } = [];

    [JsonPropertyName("availability")]
    public List<ItemAvailability> Availability { get; set; } = [];

    [JsonPropertyName("buy")]
    public List<BuyPrice> Buy { get; set; } = [];

    [JsonPropertyName("variations")]
    public List<ItemVariation> Variations { get; set; } = [];

    [JsonIgnore]
    public string Image_Url =>
        Variations.FirstOrDefault()?.ImageUrl ?? "";
}