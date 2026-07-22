using System.Text.Json.Serialization;
using Nooklet.Models.Catalogue;

namespace Nooklet.Models.IslandLife;

public class Gyroid : ACNH
{
    [JsonPropertyName("hha_base")]
    public int HhaBase { get; set; }

    [JsonPropertyName("sell")]
    public int Sell { get; set; }

    [JsonPropertyName("customizable")]
    public bool Customizable { get; set; }

    [JsonPropertyName("custom_kits")]
    public int CustomKits { get; set; }

    [JsonPropertyName("custom_kit_type")]
    public string CustomKitType { get; set; } = "";

    [JsonPropertyName("custom_body_part")]
    public string CustomBodyPart { get; set; } = "";

    [JsonPropertyName("cyrus_price")]
    public int CyrusPrice { get; set; }

    [JsonPropertyName("variation_total")]
    public int VariationTotal { get; set; }

    [JsonPropertyName("grid_width")]
    public int GridWidth { get; set; }

    [JsonPropertyName("grid_length")]
    public int GridLength { get; set; }

    [JsonPropertyName("sound")]
    public string Sound { get; set; } = "";

    [JsonPropertyName("version_added")]
    public string VersionAdded { get; set; } = "";

    [JsonPropertyName("unlocked")]
    public bool Unlocked { get; set; }

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = "";

    [JsonPropertyName("availability")]
    public List<ItemAvailability> Availability { get; set; } = [];

    [JsonPropertyName("buy")]
    public List<BuyPrice> Buy { get; set; } = [];

    [JsonPropertyName("variations")]
    public List<ItemVariation> Variations { get; set; } = [];
}