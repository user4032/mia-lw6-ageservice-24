using Microsoft.AspNetCore.Mvc;
using SmartParkingApi.Models;
using SmartParkingApi.Services;
namespace SmartParkingApi.Controllers;

[ApiController]
[Route("api/parking-zones")]
public class ParkingZonesController(IParkingZoneService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ParkingZone>>> GetAll(CancellationToken ct) => Ok(await service.GetAllAsync(ct));

    [HttpGet("{id}")]
    public async Task<ActionResult<ParkingZone>> GetById(string id, CancellationToken ct)
    {
        var zone = await service.GetByIdAsync(id, ct);
        return zone is null ? NotFound() : Ok(zone);
    }
    [HttpPost]
    public async Task<ActionResult<ParkingZone>> Create(CreateParkingZoneRequest request, CancellationToken ct)
    {
        try
        {
            var zone = await service.CreateAsync(request, ct);
            // A relative Location keeps the public HTTPS origin behind a reverse proxy.
            return Created($"/api/parking-zones/{zone.Id}", zone);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, CreateParkingZoneRequest request, CancellationToken ct)
    {
        try { return await service.UpdateAsync(id, request, ct) ? NoContent() : NotFound(); }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
