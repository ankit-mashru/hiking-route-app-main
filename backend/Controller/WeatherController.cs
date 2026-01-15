using HikingTrailApi.DTO;
using HikingTrailApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HikingTrailFinder.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class WeatherController : ControllerBase
{
    private readonly GoogleWeatherClient _weather;

    public WeatherController(GoogleWeatherClient weather) => _weather = weather;

    [HttpGet]
    public async Task<ActionResult<WeatherResponseDto>> Get(
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] int days = 7,
        [FromQuery] string units = "METRIC",
        CancellationToken ct = default)
    {
        if (lat is < -90 or > 90) return BadRequest("lat must be between -90 and 90");
        if (lng is < -180 or > 180) return BadRequest("lng must be between -180 and 180");

        days = Math.Clamp(days, 1, 10);

        var result = await _weather.GetWeatherAsync(lat, lng, days, units, ct);
        return Ok(result);
    }
}
