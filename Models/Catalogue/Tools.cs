using System.Text.Json.Serialization;
using System.Text.Json;
namespace Nooklet.Models.Catalogue;


public class ToolsModel : ACNH
{
    [JsonPropertyName("uses")]
    public JsonElement Uses { get; set; }

    [JsonPropertyName("hha_base")]
    public int HhaBase { get; set; }

    [JsonPropertyName("customizable")]
    public bool Customizable { get; set; }

    [JsonPropertyName("custom_kits")]
    public int CustomKits { get; set; }

    [JsonPropertyName("custom_body_part")]
    public string CustomBodyPart { get; set; } = "";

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
    public List<ItemVariation>? Variations { get; set; } = [];

     [JsonIgnore]
    public string Image_Url =>
        Variations?.FirstOrDefault()?.ImageUrl ?? "";
}