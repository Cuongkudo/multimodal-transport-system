using Chiwawa.Api.Domain.Entities;
using Chiwawa.Api.Domain.Enums;

namespace Chiwawa.Api.Services.Strategies;

public interface IShippingStrategy
{
    ShipmentType Supports { get; }
    decimal CalculateFee(Shipment shipment);
}
