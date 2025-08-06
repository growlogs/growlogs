namespace GrowlogsApp.Models;

public class FilterPayload
{
    public double? MinTHC { get; set; }
    public double? MaxTHC { get; set; }
    public double? MinCBD { get; set; }
    public double? MaxCBD { get; set; }
    public List<string>? Flavors { get; set; } = new();
    public List<string>? Effects { get; set; } = new();
    public int? MinIndicaRatio { get; set; }
    public int? MinSativaRatio { get; set; }
    public bool? OnlyMine { get; set; }
}