using Husky.Api.Domain.Entities;

namespace Husky.Api.Services.Strategies;

public interface IShippingStrategyResolver
{
    IShippingStrategy Resolve(Shipment shipment);
}
