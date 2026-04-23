namespace Chiwawa.Api.Options;

public sealed class ShippingRateOptions
{
    public const string SectionName = "ShippingRates";

    public decimal RoadBaseFee { get; init; } = 45000m;
    public decimal RoadRatePerKmPerKg { get; init; } = 1200m;
    public decimal RoadExpressFee { get; init; } = 85000m;
    public decimal AirBaseFee { get; init; } = 95000m;
    public decimal AirRatePerKmPerChargeableKg { get; init; } = 2600m;
    public decimal AirDangerousGoodsFee { get; init; } = 140000m;
    public decimal AirVolumetricDivisor { get; init; } = 5000m;
}
