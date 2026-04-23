using Chiwawa.Api.Domain.Enums;

namespace Chiwawa.Api.Contracts;

public sealed record ShipmentResponse
{
    public required int Id { get; init; }
    public required ShipmentType ShipmentType { get; init; }
    public required string TrackingCode { get; init; }
    public required string SenderName { get; init; }
    public required decimal WeightKg { get; init; }
    public required decimal LengthCm { get; init; }
    public required decimal WidthCm { get; init; }
    public required decimal HeightCm { get; init; }
    public required decimal DistanceKm { get; init; }
    public required decimal CalculatedFee { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required string BadgeColor { get; init; }
    public required string IconKey { get; init; }
    public required string Summary { get; init; }
    public decimal? TollFee { get; init; }
    public bool? IsExpress { get; init; }
    public decimal? SecuritySurcharge { get; init; }
    public bool? IsDangerousGoods { get; init; }
}
