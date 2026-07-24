namespace Nooklet.Models.Critters;

public class CritterSearchItem
{
    public string Name { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string Type { get; set; } = "";
    public string Location { get; set; } = "";
    public bool AvailableThisMonth { get; set; }
}