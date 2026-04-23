using Chiwawa.Api.Domain.Enums;

namespace Chiwawa.Api.Domain.Entities;

public sealed record RoadShipment(
    string TrackingCode,
    string SenderName,
    decimal WeightKg,
    decimal LengthCm,
    decimal WidthCm,
    decimal HeightCm,
    decimal DistanceKm,
    decimal TollFee,
    bool IsExpress)
    : Shipment(TrackingCode, SenderName, WeightKg, LengthCm, WidthCm, HeightCm)
{
    public override ShipmentType ShipmentType => ShipmentType.Road;
}
