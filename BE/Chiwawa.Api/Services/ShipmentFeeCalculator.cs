using Chiwawa.Api.Domain.Entities;
using Chiwawa.Api.Services.Strategies;

namespace Chiwawa.Api.Services;

public sealed class ShipmentFeeCalculator(IShippingStrategyResolver strategyResolver) : IShipmentFeeCalculator
{
    public Shipment ApplyFee(Shipment shipment)
    {
        var calculatedFee = strategyResolver.Resolve(shipment).CalculateFee(shipment);
        return shipment with { CalculatedFee = calculatedFee };
    }
}
