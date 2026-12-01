using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartParkingApi.Models;

public class ParkingZone
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal DailyRate { get; set; }
    public bool IsGreenZone { get; set; }
}
