using System.Text.Json.Serialization;
using Nooklet.Components.Pages.Museum;

namespace Nooklet.Models.Museum;

public class ArtworkInfo : ArtWork
{
    [JsonPropertyName("image_url")]
    public string ImageUrl { get; set; } = "";

    [JsonPropertyName("texture_url")]
    public string TextureUrl { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";
}