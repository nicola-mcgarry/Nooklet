
namespace Nooklet.Models.Museum;

public class MuseumSearchItem
{
    public string Name { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string Type { get; set; } = "";
    public int? Sell { get; set; }
    public bool AvailableThisMonth { get; set; }
}
