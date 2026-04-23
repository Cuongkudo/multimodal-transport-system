using Chiwawa.Api.Contracts;
using Chiwawa.Api.Data;
using Chiwawa.Api.Exceptions;
using Chiwawa.Api.Mapping;
using Microsoft.EntityFrameworkCore;

namespace Chiwawa.Api.Services;

public sealed class ShipmentService(
    ShipmentDbContext dbContext,
    IShipmentFactory shipmentFactory,
    IShipmentFeeCalculator feeCalculator) : IShipmentService
{
    public async Task<IReadOnlyList<ShipmentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var shipments = await dbContext.ShippingOrders
            .AsNoTracking()
            .OrderByDescending(shipment => shipment.CreatedAt)
            .ToListAsync(cancellationToken);

        return shipments
            .Select(shipment => shipment.ToDomain())
            .Select(shipment => shipment.ToResponse())
            .ToArray();
    }

    public async Task<ShipmentResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var shipment = await dbContext.ShippingOrders
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException($"Khong tim thay van don co ma noi bo {id}.");

        return shipment.ToDomain().ToResponse();
    }

    public async Task<ShipmentResponse> CreateAsync(ShipmentUpsertRequest request, CancellationToken cancellationToken)
    {
        var shipment = feeCalculator.ApplyFee(shipmentFactory.Create(request));
        var entity = shipment.ToEntity();

        dbContext.ShippingOrders.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        return entity.ToDomain().ToResponse();
    }

    public async Task<ShipmentResponse> UpdateAsync(int id, ShipmentUpsertRequest request, CancellationToken cancellationToken)
    {
        var current = await dbContext.ShippingOrders
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException($"Khong tim thay van don co ma noi bo {id}.");

        var updated = feeCalculator.ApplyFee(shipmentFactory.Create(request)) with
        {
            Id = id,
            CreatedAtUtc = current.CreatedAt
        };

        var entity = updated.ToEntity();
        dbContext.Entry(current).CurrentValues.SetValues(entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        return current.ToDomain().ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var shipment = await dbContext.ShippingOrders
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntityNotFoundException($"Khong tim thay van don co ma noi bo {id}.");

        dbContext.Remove(shipment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
