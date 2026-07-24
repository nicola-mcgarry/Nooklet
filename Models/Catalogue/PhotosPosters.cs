using System.Text.Json.Serialization;
using System.Text.Json;
using Nooklet.Models;


namespace Nooklet.Models.Catalogue;

public class PhotosModel : ACNH
{
    [JsonPropertyName("category")]
    public string Category { get; set; } = "";

    [JsonPropertyName("customizable")]
    public bool Customizable { get; set; }

    [JsonPropertyName("custom_kits")]
    public int CustomKits { get; set; }

    [JsonPropertyName("custom_body_part")]
    public string CustomBodyPart { get; set; } = "";

    [JsonPropertyName("interactable")]
    public bool Interactable { get; set; }

    [JsonPropertyName("version_added")]
    public string VersionAdded { get; set; } = "";

    [JsonPropertyName("unlocked")]
    public bool Unlocked { get; set; }

    [JsonPropertyName("grid_width")]
    public JsonElement GridWidth { get; set; }

    [JsonPropertyName("grid_length")]
    public JsonElement GridLength { get; set; }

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