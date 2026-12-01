using SmartParkingApi.Models;

namespace SmartParkingApi.Repositories;

public interface IParkingZoneRepository
{
    Task<List<ParkingZone>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ParkingZone?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<ParkingZone> CreateAsync(ParkingZone zone, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(ParkingZone zone, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IVehicleEntryRepository
{
    Task<VehicleEntry?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<VehicleEntry> CreateAsync(VehicleEntry entry, CancellationToken cancellationToken = default);
}

public interface IParkingTicketRepository
{
    Task<List<ParkingTicket>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ParkingTicket?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<ParkingTicket> CreateAsync(ParkingTicket ticket, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(ParkingTicket ticket, CancellationToken cancellationToken = default);
}
