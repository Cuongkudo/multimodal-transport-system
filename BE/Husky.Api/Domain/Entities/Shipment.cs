using Husky.Api.Domain.Enums;

namespace Husky.Api.Domain.Entities;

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
