using SmartParkingApi.Models;
using SmartParkingApi.Repositories;

namespace SmartParkingApi.Services;

public interface IParkingTicketService
{
    Task<ParkingCostResult> CalculateParkingCostAsync(string ticketId, CancellationToken cancellationToken = default);
    Task<RevenueStatisticsDto> GetRevenueStatisticsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}

public class ParkingTicketService : IParkingTicketService
{
    private readonly IParkingTicketRepository _ticketRepo;
    private readonly IVehicleEntryRepository _entryRepo;
    private readonly IParkingZoneRepository _zoneRepo;

    public ParkingTicketService(
        IParkingTicketRepository ticketRepo,
        IVehicleEntryRepository entryRepo,
        IParkingZoneRepository zoneRepo)
    {
        _ticketRepo = ticketRepo;
        _entryRepo = entryRepo;
        _zoneRepo = zoneRepo;
    }

    public async Task<ParkingCostResult> CalculateParkingCostAsync(string ticketId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ticketId))
            throw new ArgumentException("Ідентифікатор талона обов'язковий.", nameof(ticketId));

        var ticket = await _ticketRepo.GetByIdAsync(ticketId, cancellationToken)
            ?? throw new KeyNotFoundException($"Талон {ticketId} не знайдено.");

        var entry = await _entryRepo.GetByIdAsync(ticket.VehicleEntryId, cancellationToken)
            ?? throw new KeyNotFoundException($"Запис в'їзду {ticket.VehicleEntryId} не знайдено.");

        var zone = await _zoneRepo.GetByIdAsync(entry.ParkingZoneId, cancellationToken)
            ?? throw new KeyNotFoundException($"Паркувальну зону {entry.ParkingZoneId} не знайдено.");

        var endTime = entry.ExitTime ?? DateTime.UtcNow;
        var totalHours = Math.Max(1, (int)Math.Ceiling((endTime - entry.EntryTime).TotalHours));
        decimal baseCost = Math.Min(totalHours * zone.HourlyRate, zone.DailyRate);

        bool discountApplied = entry.IsElectric && zone.IsGreenZone;
        decimal finalAmount = discountApplied ? Math.Round(baseCost * 0.80m, 2) : baseCost;

        ticket.Amount = finalAmount;
        ticket.Status = TicketStatus.AwaitingPayment;
        await _ticketRepo.UpdateAsync(ticket, cancellationToken);

        return new ParkingCostResult(ticket.Id, finalAmount, discountApplied);
    }

    public async Task<RevenueStatisticsDto> GetRevenueStatisticsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        if (from > to)
            throw new ArgumentException("Початкова дата не може бути пізнішою за кінцеву.");

        var tickets = await _ticketRepo.GetAllAsync(cancellationToken);
        var filtered = tickets
            .Where(t => t.IssuedAt >= from && t.IssuedAt <= to)
            .ToList();

        var paid = filtered.Where(t => t.Status == TicketStatus.Paid).ToList();
        decimal totalRevenue = paid.Sum(t => t.Amount);
        decimal avgAmount = paid.Count > 0 ? Math.Round(paid.Average(t => t.Amount), 2) : 0m;

        return new RevenueStatisticsDto(filtered.Count, paid.Count, totalRevenue, avgAmount);
    }
}
