using Chiwawa.Api.Domain.Entities;
using Chiwawa.Api.Domain.Enums;
using Chiwawa.Api.Options;
using Microsoft.Extensions.Options;

namespace Chiwawa.Api.Services.Strategies;

public sealed class RoadShippingStrategy(IOptions<ShippingRateOptions> options) : IShippingStrategy
{
    private readonly ShippingRateOptions _rates = options.Value;

    public ShipmentType Supports => ShipmentType.Road;

    public decimal CalculateFee(Shipment shipment) =>
        shipment is not RoadShipment roadShipment
            ? throw new InvalidOperationException("Road strategy chá»‰ tÃ­nh cho váº­n Ä‘Æ¡n Ä‘Æ°á»ng bá»™.")
            : decimal.Round(
                _rates.RoadBaseFee
                + (roadShipment.WeightKg * roadShipment.DistanceKm * _rates.RoadRatePerKmPerKg)
                + roadShipment.TollFee
                + (roadShipment.IsExpress ? _rates.RoadExpressFee : 0m),
                0,
                MidpointRounding.AwayFromZero);
}
