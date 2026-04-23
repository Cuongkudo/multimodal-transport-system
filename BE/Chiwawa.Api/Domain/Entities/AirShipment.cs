using Chiwawa.Api.Domain.Enums;

namespace Chiwawa.Api.Domain.Entities;

public sealed record AirShipment(
    string TrackingCode,
    string SenderName,
    decimal WeightKg,
    decimal LengthCm,
    decimal WidthCm,
    decimal HeightCm,
    decimal DistanceKm,
    decimal SecuritySurcharge,
    bool IsDangerousGoods)
    : Shipment(TrackingCode, SenderName, WeightKg, LengthCm, WidthCm, HeightCm)
{
    public override ShipmentType ShipmentType => ShipmentType.Air;
}
