using System.Text.Json.Serialization;

namespace Nooklet.Models;

public class Fish : Critter
{
    [JsonPropertyName("sell_cj")]
    public int SellCJ { get; set; } 
}