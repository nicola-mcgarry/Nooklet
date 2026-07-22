using System.Text.Json.Serialization;

namespace Nooklet.Models.Catalogue;

public class MiscModel : ACNH
{
    [JsonPropertyName("stack")]
    public int Stack { get; set; }

    [JsonPropertyName("hha_base")]
    public int HhaBase { get; set; }

    [JsonPropertyName("is_fence")]
    public bool IsFence { get; set; }

    [JsonPropertyName("material_type")]
    public string MaterialType { get; set; } = "";

    [JsonPropertyName("material_seasonality")]
    public string MaterialSeasonality { get; set; } = "";

    [JsonPropertyName("material_sort")]
    public int MaterialSort { get; set; }

    [JsonPropertyName("material_name_sort")]
    public int MaterialNameSort { get; set; }

    [JsonPropertyName("material_seasonality_sort")]
    public int MaterialSeasonalitySort { get; set; }

    [JsonPropertyName("edible")]
    public bool Edible { get; set; }

    [JsonPropertyName("plant_type")]
    public string PlantType { get; set; } = "";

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
}