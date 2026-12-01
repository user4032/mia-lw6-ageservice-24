using Moq;
using SmartParkingApi.Models;
using SmartParkingApi.Repositories;
using SmartParkingApi.Services;
using Xunit;

namespace Lw5.UnitTests;

public class ParkingTicketServiceTests
{
    [Fact]
    public async Task CalculateParkingCostAsync_ElectricVehicleInGreenZone_Applies20PercentDiscount()
    {
        var ticketRepo = new Mock<IParkingTicketRepository>();
        var entryRepo = new Mock<IVehicleEntryRepository>();
        var zoneRepo = new Mock<IParkingZoneRepository>();

        var zone = new ParkingZone { Id = "z1", HourlyRate = 40m, DailyRate = 300m, IsGreenZone = true };
        var entry = new VehicleEntry { Id = "e1", ParkingZoneId = "z1", IsElectric = true, EntryTime = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc), ExitTime = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc) };
        var ticket = new ParkingTicket { Id = "t1", VehicleEntryId = "e1", Status = TicketStatus.Issued };

        ticketRepo.Setup(r => r.GetByIdAsync("t1", It.IsAny<CancellationToken>())).ReturnsAsync(ticket);
        entryRepo.Setup(r => r.GetByIdAsync("e1", It.IsAny<CancellationToken>())).ReturnsAsync(entry);
        zoneRepo.Setup(r => r.GetByIdAsync("z1", It.IsAny<CancellationToken>())).ReturnsAsync(zone);

        var service = new ParkingTicketService(ticketRepo.Object, entryRepo.Object, zoneRepo.Object);

        var result = await service.CalculateParkingCostAsync("t1", CancellationToken.None);

        Assert.Equal(64m, result.Amount);
        ticketRepo.Verify(
            r => r.UpdateAsync(It.Is<ParkingTicket>(t => t.Status == TicketStatus.AwaitingPayment), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CalculateParkingCostAsync_RegularVehicle_AppliesFullHourlyRate()
    {
        var ticketRepo = new Mock<IParkingTicketRepository>();
        var entryRepo = new Mock<IVehicleEntryRepository>();
        var zoneRepo = new Mock<IParkingZoneRepository>();

        var zone = new ParkingZone { Id = "z2", HourlyRate = 50m, DailyRate = 400m, IsGreenZone = false };
        var entry = new VehicleEntry { Id = "e2", ParkingZoneId = "z2", IsElectric = false, EntryTime = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc), ExitTime = new DateTime(2026, 1, 1, 13, 0, 0, DateTimeKind.Utc) };
        var ticket = new ParkingTicket { Id = "t2", VehicleEntryId = "e2", Status = TicketStatus.Issued };

        ticketRepo.Setup(r => r.GetByIdAsync("t2", It.IsAny<CancellationToken>())).ReturnsAsync(ticket);
        entryRepo.Setup(r => r.GetByIdAsync("e2", It.IsAny<CancellationToken>())).ReturnsAsync(entry);
        zoneRepo.Setup(r => r.GetByIdAsync("z2", It.IsAny<CancellationToken>())).ReturnsAsync(zone);

        var service = new ParkingTicketService(ticketRepo.Object, entryRepo.Object, zoneRepo.Object);

        var result = await service.CalculateParkingCostAsync("t2", CancellationToken.None);

        Assert.Equal(150m, result.Amount);
        Assert.False(result.DiscountApplied);
        ticketRepo.Verify(r => r.UpdateAsync(It.IsAny<ParkingTicket>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CalculateParkingCostAsync_TicketNotFound_ThrowsKeyNotFoundException()
    {
        var ticketRepo = new Mock<IParkingTicketRepository>();
        var entryRepo = new Mock<IVehicleEntryRepository>();
        var zoneRepo = new Mock<IParkingZoneRepository>();

        ticketRepo.Setup(r => r.GetByIdAsync("missing", It.IsAny<CancellationToken>())).ReturnsAsync((ParkingTicket?)null);

        var service = new ParkingTicketService(ticketRepo.Object, entryRepo.Object, zoneRepo.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.CalculateParkingCostAsync("missing", CancellationToken.None));
        ticketRepo.Verify(r => r.UpdateAsync(It.IsAny<ParkingTicket>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetRevenueStatisticsAsync_ValidPeriod_AggregatesPaidTickets()
    {
        var ticketRepo = new Mock<IParkingTicketRepository>();
        var entryRepo = new Mock<IVehicleEntryRepository>();
        var zoneRepo = new Mock<IParkingZoneRepository>();

        var now = DateTime.UtcNow;
        var tickets = new List<ParkingTicket>
        {
            new() { Id = "1", Status = TicketStatus.Paid, Amount = 60m, IssuedAt = now.AddHours(-2) },
            new() { Id = "2", Status = TicketStatus.Paid, Amount = 100m, IssuedAt = now.AddHours(-1) },
            new() { Id = "3", Status = TicketStatus.Cancelled, Amount = 50m, IssuedAt = now.AddHours(-1) }
        };

        ticketRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(tickets);

        var service = new ParkingTicketService(ticketRepo.Object, entryRepo.Object, zoneRepo.Object);
        var stats = await service.GetRevenueStatisticsAsync(now.AddDays(-1), now.AddDays(1), CancellationToken.None);

        Assert.Equal(3, stats.TotalTickets);
        Assert.Equal(2, stats.PaidTickets);
        Assert.Equal(160m, stats.TotalRevenue);
        Assert.Equal(80m, stats.AverageTicketAmount);
        ticketRepo.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
