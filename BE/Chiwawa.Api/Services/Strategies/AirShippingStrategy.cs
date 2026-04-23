using Chiwawa.Api.Domain.Entities;
using Chiwawa.Api.Domain.Enums;
using Chiwawa.Api.Options;
using Microsoft.Extensions.Options;

namespace Chiwawa.Api.Services.Strategies;

public sealed class AirShippingStrategy(IOptions<ShippingRateOptions> options) : IShippingStrategy
{
    private readonly ShippingRateOptions _rates = options.Value;

    public ShipmentType Supports => ShipmentType.Air;

    public decimal CalculateFee(Shipment shipment) =>
        shipment is not AirShipment airShipment
            ? throw new InvalidOperationException("Air strategy chá»‰ tÃ­nh cho váº­n Ä‘Æ¡n hÃ ng khÃ´ng.")
            : decimal.Round(
                _rates.AirBaseFee
                + (GetChargeableWeight(airShipment) * airShipment.DistanceKm * _rates.AirRatePerKmPerChargeableKg)
                + airShipment.SecuritySurcharge
                + (airShipment.IsDangerousGoods ? _rates.AirDangerousGoodsFee : 0m),
                0,
                MidpointRounding.AwayFromZero);

    private decimal GetChargeableWeight(AirShipment shipment)
    {
        var volumetricWeight = (shipment.LengthCm * shipment.WidthCm * shipment.HeightCm) / _rates.AirVolumetricDivisor;
        return decimal.Max(shipment.WeightKg, volumetricWeight);
    }
}
