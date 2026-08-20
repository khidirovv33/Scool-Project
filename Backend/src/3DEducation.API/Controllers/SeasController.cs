using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Seas.Commands;
using _3DEducation.Application.Seas.DTOs;
using _3DEducation.Application.Seas.Queries;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/seas")]
public class SeasController : ControllerBase
{
    private readonly GetSeasQueryHandler _getSeas;
    private readonly GetSeaByIdQueryHandler _getSeaById;
    private readonly CreateSeaCommandHandler _createSea;
    private readonly UpdateSeaCommandHandler _updateSea;
    private readonly DeleteSeaCommandHandler _deleteSea;

    public SeasController(
        GetSeasQueryHandler getSeas,
        GetSeaByIdQueryHandler getSeaById,
        CreateSeaCommandHandler createSea,
        UpdateSeaCommandHandler updateSea,
        DeleteSeaCommandHandler deleteSea)
    {
        _getSeas = getSeas;
        _getSeaById = getSeaById;
        _createSea = createSea;
        _updateSea = updateSea;
        _deleteSea = deleteSea;
    }

    [HttpGet]
    public async Task<ActionResult<List<SeaDto>>> GetAll(CancellationToken cancellationToken)
    {
        var seas = await _getSeas.Handle(new GetSeasQuery(), cancellationToken);
        return Ok(seas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SeaDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var sea = await _getSeaById.Handle(new GetSeaByIdQuery(id), cancellationToken);
        return sea is null ? NotFound() : Ok(sea);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPost]
    public async Task<ActionResult<SeaDto>> Create(CreateSeaRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateSeaCommand(request.Name, request.Area, request.Description, request.Latitude, request.Longitude);
        var sea = await _createSea.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = sea.Id }, sea);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPut("{id:int}")]
    public async Task<ActionResult<SeaDto>> Update(int id, UpdateSeaRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateSeaCommand(id, request.Name, request.Area, request.Description, request.Latitude, request.Longitude);
        var sea = await _updateSea.Handle(command, cancellationToken);
        return sea is null ? NotFound() : Ok(sea);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteSea.Handle(new DeleteSeaCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record CreateSeaRequest(string Name, double Area, string? Description, double Latitude, double Longitude);
public record UpdateSeaRequest(string Name, double Area, string? Description, double Latitude, double Longitude);
