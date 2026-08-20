using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Continents.DTOs;
using _3DEducation.Application.Continents.Queries;
using _3DEducation.Application.Countries.DTOs;
using _3DEducation.Application.Countries.Queries;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/continents")]
public class ContinentsController : ControllerBase
{
    private readonly GetContinentsQueryHandler _getContinents;
    private readonly GetContinentCountriesQueryHandler _getContinentCountries;

    public ContinentsController(
        GetContinentsQueryHandler getContinents,
        GetContinentCountriesQueryHandler getContinentCountries)
    {
        _getContinents = getContinents;
        _getContinentCountries = getContinentCountries;
    }

    [HttpGet]
    public async Task<ActionResult<List<ContinentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var continents = await _getContinents.Handle(new GetContinentsQuery(), cancellationToken);
        return Ok(continents);
    }

    [HttpGet("{id:int}/countries")]
    public async Task<ActionResult<List<CountryDto>>> GetCountries(int id, CancellationToken cancellationToken)
    {
        var countries = await _getContinentCountries.Handle(new GetContinentCountriesQuery(id), cancellationToken);
        return Ok(countries);
    }
}
