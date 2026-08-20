using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Cities.Commands;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Cities.Queries;
using _3DEducation.Application.Common.Models;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/cities")]
public class CitiesController : ControllerBase
{
    private readonly GetCitiesQueryHandler _getCities;
    private readonly GetCityByIdQueryHandler _getCityById;
    private readonly CreateCityCommandHandler _createCity;
    private readonly UpdateCityCommandHandler _updateCity;
    private readonly DeleteCityCommandHandler _deleteCity;

    public CitiesController(
        GetCitiesQueryHandler getCities,
        GetCityByIdQueryHandler getCityById,
        CreateCityCommandHandler createCity,
        UpdateCityCommandHandler updateCity,
        DeleteCityCommandHandler deleteCity)
    {
        _getCities = getCities;
        _getCityById = getCityById;
        _createCity = createCity;
        _updateCity = updateCity;
        _deleteCity = deleteCity;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CityDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var cities = await _getCities.Handle(new GetCitiesQuery(page, pageSize), cancellationToken);
        return Ok(cities);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CityDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var city = await _getCityById.Handle(new GetCityByIdQuery(id), cancellationToken);
        return city is null ? NotFound() : Ok(city);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPost]
    public async Task<ActionResult<CityDto>> Create(CreateCityRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateCityCommand(
            request.Name, request.CountryId, request.Population,
            request.Latitude, request.Longitude, request.Description);

        var city = await _createCity.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = city.Id }, city);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CityDto>> Update(int id, UpdateCityRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateCityCommand(
            id, request.Name, request.CountryId, request.Population,
            request.Latitude, request.Longitude, request.Description);

        var city = await _updateCity.Handle(command, cancellationToken);
        return city is null ? NotFound() : Ok(city);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteCity.Handle(new DeleteCityCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record CreateCityRequest(
    string Name,
    int CountryId,
    long Population,
    double Latitude,
    double Longitude,
    string? Description);

public record UpdateCityRequest(
    string Name,
    int CountryId,
    long Population,
    double Latitude,
    double Longitude,
    string? Description);
