using System.Text.Json.Serialization;
namespace Nooklet.Models;

public class Bugs : Critter
{
    [JsonPropertyName("weather")]
    public string Weather { get; set; } = "";

     [JsonPropertyName("sell_flick")]
    public int SellFlick { get; set; }

  
}