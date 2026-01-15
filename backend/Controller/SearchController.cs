using HikingTrailApi.Services;
using Microsoft.AspNetCore.Mvc;
using HikingTrailApi.DTO;

namespace HikingTrailApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class SearchController : ControllerBase
{
    private readonly GooglePlacesClient _places;

    public SearchController(GooglePlacesClient places) => _places = places;

    [HttpGet]
    public async Task<ActionResult<List<PlaceDto>>> Search(
    [FromQuery] string query,
    [FromQuery] double? lat,
    [FromQuery] double? lng,
    [FromQuery] int? radiusMeters,
    CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest("query is required");

        var results = await _places.SearchTextAsync(query.Trim(), lat, lng, radiusMeters, ct);
        return Ok(results);
    }
}
