namespace SmartParkingApi.Models;

public record ParkingCostResult(string TicketId, decimal Amount, bool DiscountApplied);

public record RevenueStatisticsDto(
    int TotalTickets,
    int PaidTickets,
    decimal TotalRevenue,
    decimal AverageTicketAmount);

public class CreateParkingZoneRequest
{
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal DailyRate { get; set; }
    public bool IsGreenZone { get; set; }
}
