using SmartParkingApi.Models;
using SmartParkingApi.Repositories;
namespace SmartParkingApi.Services;

public interface IParkingZoneService
{
    Task<List<ParkingZone>> GetAllAsync(CancellationToken ct = default);
    Task<ParkingZone?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<ParkingZone> CreateAsync(CreateParkingZoneRequest request, CancellationToken ct = default);
    Task<bool> UpdateAsync(string id, CreateParkingZoneRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}

public class ParkingZoneService(IParkingZoneRepository repository) : IParkingZoneService
{
    public Task<List<ParkingZone>> GetAllAsync(CancellationToken ct = default) => repository.GetAllAsync(ct);
    public Task<ParkingZone?> GetByIdAsync(string id, CancellationToken ct = default) => repository.GetByIdAsync(id, ct);
    public Task<bool> DeleteAsync(string id, CancellationToken ct = default) => repository.DeleteAsync(id, ct);
    public Task<ParkingZone> CreateAsync(CreateParkingZoneRequest request, CancellationToken ct = default)
    {
        Validate(request);
        var zone = new ParkingZone();
        Apply(zone, request);
        return repository.CreateAsync(zone, ct);
    }
    public async Task<bool> UpdateAsync(string id, CreateParkingZoneRequest request, CancellationToken ct = default)
    {
        Validate(request);
        var zone = await repository.GetByIdAsync(id, ct);
        if (zone is null) return false;
        Apply(zone, request);
        return await repository.UpdateAsync(zone, ct);
    }
    private static void Validate(CreateParkingZoneRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.Name) || request.Capacity <= 0 || request.HourlyRate < 0 || request.DailyRate < 0)
            throw new ArgumentException("Некоректні параметри паркувальної зони.", nameof(request));
    }
    private static void Apply(ParkingZone zone, CreateParkingZoneRequest request)
    {
        zone.Name = request.Name.Trim();
        zone.Capacity = request.Capacity;
        zone.HourlyRate = request.HourlyRate;
        zone.DailyRate = request.DailyRate;
        zone.IsGreenZone = request.IsGreenZone;
    }
}
