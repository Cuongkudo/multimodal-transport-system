using Husky.Api.Domain.Entities;
using Husky.Api.Domain.Enums;

namespace Husky.Api.Services.Strategies;

public sealed class ShippingStrategyResolver(IEnumerable<IShippingStrategy> strategies) : IShippingStrategyResolver
{
    private readonly IReadOnlyDictionary<ShipmentType, IShippingStrategy> _strategies =
        strategies.ToDictionary(strategy => strategy.Supports);

    public IShippingStrategy Resolve(Shipment shipment) =>
        shipment switch
        {
            RoadShipment => GetStrategy(ShipmentType.Road),
            AirShipment => GetStrategy(ShipmentType.Air),
            _ => throw new InvalidOperationException($"Chưa cấu hình chiến lược cho loại {shipment.GetType().Name}.")
        };

    private IShippingStrategy GetStrategy(ShipmentType shipmentType) =>
        _strategies.TryGetValue(shipmentType, out var strategy)
            ? strategy
            : throw new InvalidOperationException($"Không tìm thấy strategy cho {shipmentType}.");
}
