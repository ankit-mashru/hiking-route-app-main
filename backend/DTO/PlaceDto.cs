using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HikingTrailApi.DTO
{
    public sealed record PlaceDto(
    string PlaceId,
    string Name,
    string? FormattedAddress,
    double Lat,
    double Lng,
    double? RatingF
);
}