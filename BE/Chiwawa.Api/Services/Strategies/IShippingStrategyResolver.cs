using Chiwawa.Api.Domain.Entities;

namespace Chiwawa.Api.Services.Strategies;

public interface IShippingStrategyResolver
{
    IShippingStrategy Resolve(Shipment shipment);
}
