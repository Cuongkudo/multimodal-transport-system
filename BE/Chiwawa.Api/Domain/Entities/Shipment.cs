using Chiwawa.Api.Domain.Enums;

namespace Chiwawa.Api.Domain.Entities;

public abstract record Shipment(
    string TrackingCode,
    string SenderName,
    decimal WeightKg,
    decimal LengthCm,
    decimal WidthCm,
    decimal HeightCm)
{
    public int Id { get; init; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public decimal CalculatedFee { get; init; }
    public abstract ShipmentType ShipmentType { get; }
}
