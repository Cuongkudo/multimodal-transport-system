using Husky.Api.Domain.Entities;

namespace Husky.Api.Services;

public interface IShipmentFeeCalculator
{
    Shipment ApplyFee(Shipment shipment);
}
