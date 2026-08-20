using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Search.DTOs;
using _3DEducation.Application.Search.Queries;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    private readonly SearchQueryHandler _search;

    public SearchController(SearchQueryHandler search)
    {
        _search = search;
    }

    [HttpGet]
    public async Task<ActionResult<List<SearchResultDto>>> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        var results = await _search.Handle(new SearchQuery(q), cancellationToken);
        return Ok(results);
    }
}
