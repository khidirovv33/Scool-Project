using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Cities.Queries;
using _3DEducation.Application.Common.Models;
using _3DEducation.Application.Countries.Commands;
using _3DEducation.Application.Countries.DTOs;
using _3DEducation.Application.Countries.Queries;
using _3DEducation.Application.Mountains.DTOs;
using _3DEducation.Application.Mountains.Queries;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/countries")]
public class CountriesController : ControllerBase
{
    private readonly GetCountriesQueryHandler _getCountries;
    private readonly GetCountryByIdQueryHandler _getCountryById;
    private readonly GetCountryCitiesQueryHandler _getCountryCities;
    private readonly GetCountryMountainsQueryHandler _getCountryMountains;
    private readonly CreateCountryCommandHandler _createCountry;
    private readonly UpdateCountryCommandHandler _updateCountry;
    private readonly DeleteCountryCommandHandler _deleteCountry;

    public CountriesController(
        GetCountriesQueryHandler getCountries,
        GetCountryByIdQueryHandler getCountryById,
        GetCountryCitiesQueryHandler getCountryCities,
        GetCountryMountainsQueryHandler getCountryMountains,
        CreateCountryCommandHandler createCountry,
        UpdateCountryCommandHandler updateCountry,
        DeleteCountryCommandHandler deleteCountry)
    {
        _getCountries = getCountries;
        _getCountryById = getCountryById;
        _getCountryCities = getCountryCities;
        _getCountryMountains = getCountryMountains;
        _createCountry = createCountry;
        _updateCountry = updateCountry;
        _deleteCountry = deleteCountry;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CountryDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var countries = await _getCountries.Handle(new GetCountriesQuery(page, pageSize), cancellationToken);
        return Ok(countries);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CountryDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var country = await _getCountryById.Handle(new GetCountryByIdQuery(id), cancellationToken);
        return country is null ? NotFound() : Ok(country);
    }

    [HttpGet("{id:int}/cities")]
    public async Task<ActionResult<List<CityDto>>> GetCities(int id, CancellationToken cancellationToken)
    {
        var cities = await _getCountryCities.Handle(new GetCountryCitiesQuery(id), cancellationToken);
        return Ok(cities);
    }

    [HttpGet("{id:int}/mountains")]
    public async Task<ActionResult<List<MountainDto>>> GetMountains(int id, CancellationToken cancellationToken)
    {
        var mountains = await _getCountryMountains.Handle(new GetCountryMountainsQuery(id), cancellationToken);
        return Ok(mountains);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPost]
    public async Task<ActionResult<CountryDto>> Create(CreateCountryRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateCountryCommand(
            request.Name, request.Code, request.Capital, request.Area,
            request.Population, request.Description, request.Latitude, request.Longitude, request.ContinentId);

        var country = await _createCountry.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = country.Id }, country);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CountryDto>> Update(int id, UpdateCountryRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateCountryCommand(
            id, request.Name, request.Code, request.Capital, request.Area,
            request.Population, request.Description, request.Latitude, request.Longitude, request.ContinentId);

        var country = await _updateCountry.Handle(command, cancellationToken);
        return country is null ? NotFound() : Ok(country);
    }

    // TODO: [Authorize(Roles = "Admin")] — после реализации Auth (Phase 6)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteCountry.Handle(new DeleteCountryCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record CreateCountryRequest(
    string Name,
    string Code,
    string Capital,
    decimal Area,
    long Population,
    string? Description,
    double Latitude,
    double Longitude,
    int ContinentId);

public record UpdateCountryRequest(
    string Name,
    string Code,
    string Capital,
    decimal Area,
    long Population,
    string? Description,
    double Latitude,
    double Longitude,
    int ContinentId);
