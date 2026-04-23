using Chiwawa.Api.Contracts;
using Chiwawa.Api.Domain.Entities;

namespace Chiwawa.Api.Services;

public interface IShipmentFactory
{
    Shipment Create(ShipmentUpsertRequest request);
}
