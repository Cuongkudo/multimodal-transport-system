using Husky.Api.Domain.Entities;
using Husky.Api.Domain.Enums;
using Husky.Api.Options;
using Microsoft.Extensions.Options;

namespace Husky.Api.Services.Strategies;

public sealed class RoadShippingStrategy(IOptions<ShippingRateOptions> options) : IShippingStrategy
{
    private readonly ShippingRateOptions _rates = options.Value;

    public ShipmentType Supports => ShipmentType.Road;

    public decimal CalculateFee(Shipment shipment) =>
        shipment is not RoadShipment roadShipment
            ? throw new InvalidOperationException("Road strategy chỉ tính cho vận đơn đường bộ.")
            : decimal.Round(
                _rates.RoadBaseFee
                + (roadShipment.WeightKg * roadShipment.DistanceKm * _rates.RoadRatePerKmPerKg)
                + roadShipment.TollFee
                + (roadShipment.IsExpress ? _rates.RoadExpressFee : 0m),
                0,
                MidpointRounding.AwayFromZero);
}
