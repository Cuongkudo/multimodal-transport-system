using Chiwawa.Api.Contracts;
using Chiwawa.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chiwawa.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ShipmentsController(IShipmentService shipmentService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ShipmentResponse>> GetAll(CancellationToken cancellationToken) =>
        shipmentService.GetAllAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public Task<ShipmentResponse> GetById(int id, CancellationToken cancellationToken) =>
        shipmentService.GetByIdAsync(id, cancellationToken);

    [HttpPost]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(ShipmentUpsertRequest request, CancellationToken cancellationToken)
    {
        var createdShipment = await shipmentService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = createdShipment.Id }, createdShipment);
    }

    [HttpPut("{id:int}")]
    public Task<ShipmentResponse> Update(int id, ShipmentUpsertRequest request, CancellationToken cancellationToken) =>
        shipmentService.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await shipmentService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
