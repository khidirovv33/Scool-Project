using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Oceans.Commands;
using _3DEducation.Application.Oceans.DTOs;
using _3DEducation.Application.Oceans.Queries;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/oceans")]
public class OceansController : ControllerBase
{
    private readonly GetOceansQueryHandler _getOceans;
    private readonly GetOceanByIdQueryHandler _getOceanById;
    private readonly CreateOceanCommandHandler _createOcean;
    private readonly UpdateOceanCommandHandler _updateOcean;
    private readonly DeleteOceanCommandHandler _deleteOcean;

    public OceansController(
        GetOceansQueryHandler getOceans,
        GetOceanByIdQueryHandler getOceanById,
        CreateOceanCommandHandler createOcean,
        UpdateOceanCommandHandler updateOcean,
        DeleteOceanCommandHandler deleteOcean)
    {
        _getOceans = getOceans;
        _getOceanById = getOceanById;
        _createOcean = createOcean;
        _updateOcean = updateOcean;
        _deleteOcean = deleteOcean;
    }

    [HttpGet]
    public async Task<ActionResult<List<OceanDto>>> GetAll(CancellationToken cancellationToken)
    {
        var oceans = await _getOceans.Handle(new GetOceansQuery(), cancellationToken);
        return Ok(oceans);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OceanDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var ocean = await _getOceanById.Handle(new GetOceanByIdQuery(id), cancellationToken);
        return ocean is null ? NotFound() : Ok(ocean);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPost]
    public async Task<ActionResult<OceanDto>> Create(CreateOceanRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateOceanCommand(request.Name, request.Area, request.Description, request.Latitude, request.Longitude);
        var ocean = await _createOcean.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = ocean.Id }, ocean);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPut("{id:int}")]
    public async Task<ActionResult<OceanDto>> Update(int id, UpdateOceanRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateOceanCommand(id, request.Name, request.Area, request.Description, request.Latitude, request.Longitude);
        var ocean = await _updateOcean.Handle(command, cancellationToken);
        return ocean is null ? NotFound() : Ok(ocean);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteOcean.Handle(new DeleteOceanCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record CreateOceanRequest(string Name, double Area, string? Description, double Latitude, double Longitude);
public record UpdateOceanRequest(string Name, double Area, string? Description, double Latitude, double Longitude);
