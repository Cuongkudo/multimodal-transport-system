using Chiwawa.Api.Domain.Entities;

namespace Chiwawa.Api.Services;

public interface IShipmentFeeCalculator
{
    Shipment ApplyFee(Shipment shipment);
}
