using MongoDB.Bson;
using MongoDB.Driver;
using SmartParkingApi.Models;

namespace SmartParkingApi.Repositories;

public class MongoParkingZoneRepository : IParkingZoneRepository
{
    private readonly IMongoCollection<ParkingZone> _collection;

    public MongoParkingZoneRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<ParkingZone>("parking_zones");
    }

    public async Task<List<ParkingZone>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _collection.Find(_ => true).ToListAsync(cancellationToken);

    public async Task<ParkingZone?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;
        return await _collection.Find(z => z.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ParkingZone> CreateAsync(ParkingZone zone, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(zone.Id))
            zone.Id = ObjectId.GenerateNewId().ToString();
        await _collection.InsertOneAsync(zone, cancellationToken: cancellationToken);
        return zone;
    }

    public async Task<bool> UpdateAsync(ParkingZone zone, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(zone.Id, out _))
            return false;
        var res = await _collection.ReplaceOneAsync(z => z.Id == zone.Id, zone, cancellationToken: cancellationToken);
        return res.MatchedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;
        var res = await _collection.DeleteOneAsync(z => z.Id == id, cancellationToken);
        return res.DeletedCount > 0;
    }
}

public class MongoVehicleEntryRepository : IVehicleEntryRepository
{
    private readonly IMongoCollection<VehicleEntry> _collection;

    public MongoVehicleEntryRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<VehicleEntry>("vehicle_entries");
    }

    public async Task<VehicleEntry?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;
        return await _collection.Find(e => e.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<VehicleEntry> CreateAsync(VehicleEntry entry, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entry.Id))
            entry.Id = ObjectId.GenerateNewId().ToString();
        await _collection.InsertOneAsync(entry, cancellationToken: cancellationToken);
        return entry;
    }
}

public class MongoParkingTicketRepository : IParkingTicketRepository
{
    private readonly IMongoCollection<ParkingTicket> _collection;

    public MongoParkingTicketRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<ParkingTicket>("parking_tickets");
    }

    public async Task<List<ParkingTicket>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _collection.Find(_ => true).ToListAsync(cancellationToken);

    public async Task<ParkingTicket?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;
        return await _collection.Find(t => t.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ParkingTicket> CreateAsync(ParkingTicket ticket, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ticket.Id))
            ticket.Id = ObjectId.GenerateNewId().ToString();
        await _collection.InsertOneAsync(ticket, cancellationToken: cancellationToken);
        return ticket;
    }

    public async Task<bool> UpdateAsync(ParkingTicket ticket, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(ticket.Id, out _))
            return false;
        var res = await _collection.ReplaceOneAsync(t => t.Id == ticket.Id, ticket, cancellationToken: cancellationToken);
        return res.MatchedCount > 0;
    }
}
