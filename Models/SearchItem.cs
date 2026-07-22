namespace Nooklet.Models;

public class SearchItem
{
    public string Name { get; set; } = "";
    public string Route { get; set; } = "";
    public string Category { get; set; } = "";
    public List<string> Keywords { get; set; } = [];
}