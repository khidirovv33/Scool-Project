using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Lakes.Commands;
using _3DEducation.Application.Lakes.DTOs;
using _3DEducation.Application.Lakes.Queries;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/lakes")]
public class LakesController : ControllerBase
{
    private readonly GetLakesQueryHandler _getLakes;
    private readonly GetLakeByIdQueryHandler _getLakeById;
    private readonly CreateLakeCommandHandler _createLake;
    private readonly UpdateLakeCommandHandler _updateLake;
    private readonly DeleteLakeCommandHandler _deleteLake;

    public LakesController(
        GetLakesQueryHandler getLakes,
        GetLakeByIdQueryHandler getLakeById,
        CreateLakeCommandHandler createLake,
        UpdateLakeCommandHandler updateLake,
        DeleteLakeCommandHandler deleteLake)
    {
        _getLakes = getLakes;
        _getLakeById = getLakeById;
        _createLake = createLake;
        _updateLake = updateLake;
        _deleteLake = deleteLake;
    }

    [HttpGet]
    public async Task<ActionResult<List<LakeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var lakes = await _getLakes.Handle(new GetLakesQuery(), cancellationToken);
        return Ok(lakes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LakeDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var lake = await _getLakeById.Handle(new GetLakeByIdQuery(id), cancellationToken);
        return lake is null ? NotFound() : Ok(lake);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPost]
    public async Task<ActionResult<LakeDto>> Create(CreateLakeRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateLakeCommand(request.Name, request.Area, request.Depth, request.Description, request.Latitude, request.Longitude);
        var lake = await _createLake.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = lake.Id }, lake);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPut("{id:int}")]
    public async Task<ActionResult<LakeDto>> Update(int id, UpdateLakeRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateLakeCommand(id, request.Name, request.Area, request.Depth, request.Description, request.Latitude, request.Longitude);
        var lake = await _updateLake.Handle(command, cancellationToken);
        return lake is null ? NotFound() : Ok(lake);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteLake.Handle(new DeleteLakeCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record CreateLakeRequest(string Name, double Area, double Depth, string? Description, double Latitude, double Longitude);
public record UpdateLakeRequest(string Name, double Area, double Depth, string? Description, double Latitude, double Longitude);
