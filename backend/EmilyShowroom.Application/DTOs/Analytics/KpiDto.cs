namespace EmilyShowroom.Application.DTOs.Analytics;

public class KpiDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string Trend { get; set; } = string.Empty;
}
