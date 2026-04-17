using Husky.Api.Domain.Entities;
using Husky.Api.Services.Strategies;

namespace Husky.Api.Services;

public sealed class ShipmentFeeCalculator(IShippingStrategyResolver strategyResolver) : IShipmentFeeCalculator
{
    public Shipment ApplyFee(Shipment shipment)
    {
        var calculatedFee = strategyResolver.Resolve(shipment).CalculateFee(shipment);
        return shipment with { CalculatedFee = calculatedFee };
    }
}
