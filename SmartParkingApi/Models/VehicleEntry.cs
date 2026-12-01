using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartParkingApi.Models;

public class VehicleEntry
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string ParkingZoneId { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public bool IsElectric { get; set; }
    public DateTime EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
}
