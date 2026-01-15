using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HikingTrailApi.DTO;
using HikingTrailApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HikingTrailApi.Controller
{
    [ApiController]
    [Route("[controller]")]
    public sealed class PlaceController : ControllerBase
{
    private readonly GooglePlacesClient _places;

    public PlaceController(GooglePlacesClient places) => _places = places;

    [HttpGet("{placeId}")]
    public async Task<ActionResult<PlaceDetailDto>> Get(string placeId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(placeId)) return BadRequest();

        var detail = await _places.GetPlaceDetailsAsync(placeId.Trim(), ct);
        if (detail is null) return NotFound();

        return Ok(detail);
    }
}
}