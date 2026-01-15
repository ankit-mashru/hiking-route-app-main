using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HikingTrailApi.DTO
{
    public sealed record PlaceDetailDto(
    string PlaceId,
    string Name,
    string? FormattedAddress,
    double Lat,
    double Lng,
    double? Rating,
    string? GoogleMapsUri,
    IReadOnlyList<string> Types
);
}