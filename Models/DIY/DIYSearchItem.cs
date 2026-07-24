namespace Nooklet.Models.DIY;

public class DIYSearchItem
{
    public string Name { get; set; } = "";
    
    public string ImageUrl { get; set; } = "";

    public string Type { get; set; } = "";

    public string Location { get; set; } = "";

    public int SerialId { get; set; }

    public List<string> Categories { get; set; } = [];



}