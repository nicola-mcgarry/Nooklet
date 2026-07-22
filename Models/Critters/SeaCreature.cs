using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class SeaCreatures : Critter
{
   [JsonPropertyName("shadow_movement")]
    public string ShadowMovement { get; set; } = "";
}