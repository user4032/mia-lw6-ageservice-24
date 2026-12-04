using Moq;
using SmartParkingApi.Models;
using SmartParkingApi.Repositories;
using SmartParkingApi.Services;
using Xunit;
namespace Lw6.UnitTests;
public class ParkingTicketServiceEdgeTests
{
    private readonly Mock<IParkingTicketRepository> tickets = new();
    private readonly Mock<IVehicleEntryRepository> entries = new();
    private readonly Mock<IParkingZoneRepository> zones = new();
    private ParkingTicketService Service => new(tickets.Object, entries.Object, zones.Object);

    [Fact]
    public async Task Revenue_EmptyCollection_ReturnsZeroAndReadsOnce()
    {
        tickets.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var result = await Service.GetRevenueStatisticsAsync(DateTime.MinValue, DateTime.MaxValue);
        Assert.Equal(new RevenueStatisticsDto(0,0,0,0), result);
        tickets.Verify(r=>r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact]
    public async Task Revenue_InvalidPeriod_ThrowsWithoutReadingRepository()
    {
        var from = new DateTime(2026,1,2);
        await Assert.ThrowsAsync<ArgumentException>(()=>Service.GetRevenueStatisticsAsync(from, from.AddDays(-1)));
        tickets.Verify(r=>r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact]
    public async Task Revenue_PeriodBoundaries_ExcludesOutsideAndUnpaidAmounts()
    {
        var from = new DateTime(2026,1,1); var to = from.AddDays(1);
        tickets.Setup(r=>r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([
            new() {Status=TicketStatus.Paid, Amount=30, IssuedAt=from},
            new() {Status=TicketStatus.Paid, Amount=50, IssuedAt=to},
            new() {Status=TicketStatus.Issued, Amount=200, IssuedAt=from},
            new() {Status=TicketStatus.Paid, Amount=999, IssuedAt=from.AddTicks(-1)},
            new() {Status=TicketStatus.Paid, Amount=999, IssuedAt=to.AddTicks(1)}]);
        var result = await Service.GetRevenueStatisticsAsync(from,to);
        Assert.Equal(new RevenueStatisticsDto(3,2,80,40),result);
    }
    [Theory]
    [InlineData(0, false, false, 50)]
    [InlineData(61, false, false, 100)]
    [InlineData(600, false, false, 300)]
    [InlineData(120, true, false, 100)]
    [InlineData(120, false, true, 100)]
    [InlineData(120, true, true, 80)]
    public async Task Cost_MinimumHourCeilingCapAndDiscount_AreCorrect(int minutes,bool electric,bool green,int expected)
    {
        var start = new DateTime(2026,1,1,10,0,0,DateTimeKind.Utc);
        tickets.Setup(r=>r.GetByIdAsync("t",It.IsAny<CancellationToken>())).ReturnsAsync(new ParkingTicket {Id="t",VehicleEntryId="e"});
        entries.Setup(r=>r.GetByIdAsync("e",It.IsAny<CancellationToken>())).ReturnsAsync(new VehicleEntry {ParkingZoneId="z",EntryTime=start,ExitTime=start.AddMinutes(minutes),IsElectric=electric});
        zones.Setup(r=>r.GetByIdAsync("z",It.IsAny<CancellationToken>())).ReturnsAsync(new ParkingZone {HourlyRate=50,DailyRate=300,IsGreenZone=green});
        var result = await Service.CalculateParkingCostAsync("t");
        Assert.Equal(expected,result.Amount);
        Assert.Equal(electric && green,result.DiscountApplied);
        tickets.Verify(r=>r.UpdateAsync(It.Is<ParkingTicket>(t=>t.Amount==expected && t.Status==TicketStatus.AwaitingPayment),It.IsAny<CancellationToken>()),Times.Once);
    }
    [Theory]
    [InlineData("")] [InlineData(" ")] [InlineData(null)]
    public async Task Cost_EmptyId_ThrowsWithoutRepositoryCalls(string? id)
    {
        var service = Service;
        await Assert.ThrowsAsync<ArgumentException>(()=>service.CalculateParkingCostAsync(id!));
        tickets.VerifyNoOtherCalls();
    }
    [Fact]
    public async Task Cost_MissingEntry_ThrowsWithoutUpdatingTicket()
    {
        tickets.Setup(r=>r.GetByIdAsync("t",It.IsAny<CancellationToken>())).ReturnsAsync(new ParkingTicket {VehicleEntryId="missing"});
        await Assert.ThrowsAsync<KeyNotFoundException>(()=>Service.CalculateParkingCostAsync("t"));
        tickets.Verify(r=>r.UpdateAsync(It.IsAny<ParkingTicket>(),It.IsAny<CancellationToken>()),Times.Never);
    }
}
