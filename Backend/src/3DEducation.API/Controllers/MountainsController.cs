using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Mountains.Commands;
using _3DEducation.Application.Mountains.DTOs;
using _3DEducation.Application.Mountains.Queries;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/mountains")]
public class MountainsController : ControllerBase
{
    private readonly GetMountainsQueryHandler _getMountains;
    private readonly GetMountainByIdQueryHandler _getMountainById;
    private readonly CreateMountainCommandHandler _createMountain;
    private readonly UpdateMountainCommandHandler _updateMountain;
    private readonly DeleteMountainCommandHandler _deleteMountain;

    public MountainsController(
        GetMountainsQueryHandler getMountains,
        GetMountainByIdQueryHandler getMountainById,
        CreateMountainCommandHandler createMountain,
        UpdateMountainCommandHandler updateMountain,
        DeleteMountainCommandHandler deleteMountain)
    {
        _getMountains = getMountains;
        _getMountainById = getMountainById;
        _createMountain = createMountain;
        _updateMountain = updateMountain;
        _deleteMountain = deleteMountain;
    }

    [HttpGet]
    public async Task<ActionResult<List<MountainDto>>> GetAll(CancellationToken cancellationToken)
    {
        var mountains = await _getMountains.Handle(new GetMountainsQuery(), cancellationToken);
        return Ok(mountains);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MountainDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var mountain = await _getMountainById.Handle(new GetMountainByIdQuery(id), cancellationToken);
        return mountain is null ? NotFound() : Ok(mountain);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPost]
    public async Task<ActionResult<MountainDto>> Create(CreateMountainRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateMountainCommand(
            request.Name, request.Height, request.Latitude, request.Longitude, request.Description, request.CountryId);

        var mountain = await _createMountain.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = mountain.Id }, mountain);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPut("{id:int}")]
    public async Task<ActionResult<MountainDto>> Update(int id, UpdateMountainRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateMountainCommand(
            id, request.Name, request.Height, request.Latitude, request.Longitude, request.Description, request.CountryId);

        var mountain = await _updateMountain.Handle(command, cancellationToken);
        return mountain is null ? NotFound() : Ok(mountain);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteMountain.Handle(new DeleteMountainCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record CreateMountainRequest(string Name, double Height, double Latitude, double Longitude, string? Description, int CountryId);
public record UpdateMountainRequest(string Name, double Height, double Latitude, double Longitude, string? Description, int CountryId);
