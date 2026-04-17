using Husky.Api.Contracts;
using Husky.Api.Domain.Entities;

namespace Husky.Api.Services;

public interface IShipmentFactory
{
    Shipment Create(ShipmentUpsertRequest request);
}
