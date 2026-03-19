namespace EmilyShowroom.Application.DTOs.Analytics;

public class TopProductDto
{
    public string Name { get; set; } = string.Empty;
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
}
