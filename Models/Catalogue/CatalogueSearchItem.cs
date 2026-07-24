
namespace Nooklet.Models.Catalogue;

public class CatalogueSearchItem
{
    public string Name { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string Type { get; set; } = "";
    public int? Sell { get; set; }
    public bool AvailableThisMonth { get; set; }
}
