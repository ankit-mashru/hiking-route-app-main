using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HikingTrailApi.DTO
{

    public sealed record WeatherCurrentDto(
        string Time,
        double? TemperatureC,
        double? FeelsLikeC,
        double? WindSpeedKph,
        int? WeatherCode
    );

    public sealed record WeatherDailyDto(
        string Date,
        double? TempMaxC,
        double? TempMinC,
        double? PrecipitationMm,
        int? WeatherCode
    );

    public sealed record WeatherResponseDto(
        double Latitude,
        double Longitude,
        string UnitsSystem,
        WeatherCurrentDto? Current,
        IReadOnlyList<WeatherDailyDto> Daily
    );

}