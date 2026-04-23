using Chiwawa.Api.Contracts;

namespace Chiwawa.Api.Services;

public interface IShipmentService
{
    Task<IReadOnlyList<ShipmentResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ShipmentResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<ShipmentResponse> CreateAsync(ShipmentUpsertRequest request, CancellationToken cancellationToken);
    Task<ShipmentResponse> UpdateAsync(int id, ShipmentUpsertRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
