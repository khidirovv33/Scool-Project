using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Rivers.Commands;
using _3DEducation.Application.Rivers.DTOs;
using _3DEducation.Application.Rivers.Queries;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/rivers")]
public class RiversController : ControllerBase
{
    private readonly GetRiversQueryHandler _getRivers;
    private readonly GetRiverByIdQueryHandler _getRiverById;
    private readonly CreateRiverCommandHandler _createRiver;
    private readonly UpdateRiverCommandHandler _updateRiver;
    private readonly DeleteRiverCommandHandler _deleteRiver;

    public RiversController(
        GetRiversQueryHandler getRivers,
        GetRiverByIdQueryHandler getRiverById,
        CreateRiverCommandHandler createRiver,
        UpdateRiverCommandHandler updateRiver,
        DeleteRiverCommandHandler deleteRiver)
    {
        _getRivers = getRivers;
        _getRiverById = getRiverById;
        _createRiver = createRiver;
        _updateRiver = updateRiver;
        _deleteRiver = deleteRiver;
    }

    [HttpGet]
    public async Task<ActionResult<List<RiverDto>>> GetAll(CancellationToken cancellationToken)
    {
        var rivers = await _getRivers.Handle(new GetRiversQuery(), cancellationToken);
        return Ok(rivers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RiverDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var river = await _getRiverById.Handle(new GetRiverByIdQuery(id), cancellationToken);
        return river is null ? NotFound() : Ok(river);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPost]
    public async Task<ActionResult<RiverDto>> Create(CreateRiverRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateRiverCommand(request.Name, request.Length, request.Description, request.Latitude, request.Longitude);
        var river = await _createRiver.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = river.Id }, river);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPut("{id:int}")]
    public async Task<ActionResult<RiverDto>> Update(int id, UpdateRiverRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateRiverCommand(id, request.Name, request.Length, request.Description, request.Latitude, request.Longitude);
        var river = await _updateRiver.Handle(command, cancellationToken);
        return river is null ? NotFound() : Ok(river);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteRiver.Handle(new DeleteRiverCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record CreateRiverRequest(string Name, double Length, string? Description, double Latitude, double Longitude);
public record UpdateRiverRequest(string Name, double Length, string? Description, double Latitude, double Longitude);
