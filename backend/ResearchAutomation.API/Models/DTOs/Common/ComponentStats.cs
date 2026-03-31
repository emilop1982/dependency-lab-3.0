namespace ResearchAutomation.API.Models.DTOs.Common;

/// <summary>
/// Basic statistics for a single component
/// </summary>
public class ComponentStats
{
    public double Mean { get; set; }
    public double Median { get; set; }
    public double StdDev { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
    public int Count { get; set; }
}
