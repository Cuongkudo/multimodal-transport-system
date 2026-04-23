using Chiwawa.Api.Domain.Entities;
using Chiwawa.Api.Domain.Enums;

namespace Chiwawa.Api.Services.Strategies;

public sealed class ShippingStrategyResolver(IEnumerable<IShippingStrategy> strategies) : IShippingStrategyResolver
{
    private readonly IReadOnlyDictionary<ShipmentType, IShippingStrategy> _strategies =
        strategies.ToDictionary(strategy => strategy.Supports);

    public IShippingStrategy Resolve(Shipment shipment) =>
        shipment switch
        {
            RoadShipment => GetStrategy(ShipmentType.Road),
            AirShipment => GetStrategy(ShipmentType.Air),
            _ => throw new InvalidOperationException($"ChÆ°a cáº¥u hÃ¬nh chiáº¿n lÆ°á»£c cho loáº¡i {shipment.GetType().Name}.")
        };

    private IShippingStrategy GetStrategy(ShipmentType shipmentType) =>
        _strategies.TryGetValue(shipmentType, out var strategy)
            ? strategy
            : throw new InvalidOperationException($"KhÃ´ng tÃ¬m tháº¥y strategy cho {shipmentType}.");
}
