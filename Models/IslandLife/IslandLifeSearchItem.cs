namespace Nooklet.Models.IslandLife;

public class IslandLifeSearchItem
{
    public string Name { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string Type { get; set; } = "";
    public string Location { get; set; } = "";
    public bool AvailableThisMonth { get; set; }
}