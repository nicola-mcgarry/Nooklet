namespace Nooklet.Models;

public class BreadcrumbItem
{
    public string Label { get; set; } = "";
    public string? Href { get; set; }
    public bool IsCurrentPage { get; set; }
}