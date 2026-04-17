using Husky.Api.Domain.Entities;
using Husky.Api.Domain.Enums;

namespace Husky.Api.Services.Strategies;

public interface IShippingStrategy
{
    ShipmentType Supports { get; }
    decimal CalculateFee(Shipment shipment);
}
