using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using HikingTrailApi.DTO;
using Microsoft.Extensions.Options;

namespace HikingTrailApi.Services;

public sealed class GooglePlacesClient
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    public GooglePlacesClient(HttpClient http, IOptions<Options.GoogleMapsOptions> options)
    {
        _http = http;
        _apiKey = options.Value.ApiKey;
    }

    public async Task<List<PlaceDto>> SearchTextAsync(
        string query,
        double? lat,
        double? lng,
        int? radiusMeters,
        CancellationToken ct){
        var url = "https://places.googleapis.com/v1/places:searchText";

        var body = new Dictionary<string, object?>
        {
            ["textQuery"] = query,
            ["maxResultCount"] = 15
        };
        if (lat.HasValue && lng.HasValue)
        {
            body["locationBias"] = new
            {
                circle = new
                {
                    center = new { latitude = lat.Value, longitude = lng.Value },
                    radius = (radiusMeters ?? 25000)
                }
            };
        }

        using var req = new HttpRequestMessage(HttpMethod.Post, url);
        req.Headers.Add("X-Goog-Api-Key", _apiKey);

        req.Headers.Add("X-Goog-FieldMask",
            "places.id,places.displayName,places.formattedAddress,places.location,places.rating");

        req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        using var res = await _http.SendAsync(req, ct);
        res.EnsureSuccessStatusCode();

        var json = await res.Content.ReadAsStringAsync(ct);

        using var doc = JsonDocument.Parse(json);
        var places = new List<PlaceDto>();

        if (!doc.RootElement.TryGetProperty("places", out var placesEl) || placesEl.ValueKind != JsonValueKind.Array)
            return places;

        foreach (var p in placesEl.EnumerateArray())
        {
            var id = p.GetProperty("id").GetString() ?? "";
            var name = p.GetProperty("displayName").GetProperty("text").GetString() ?? "(Unnamed)";
            var address = p.TryGetProperty("formattedAddress", out var addrEl) ? addrEl.GetString() : null;

            var loc = p.GetProperty("location");
            var latit = loc.GetProperty("latitude").GetDouble();
            var lngit = loc.GetProperty("longitude").GetDouble();

            double? rating = null;
            if (p.TryGetProperty("rating", out var rEl) && rEl.ValueKind == JsonValueKind.Number)
                rating = rEl.GetDouble();

            places.Add(new PlaceDto(id, name, address, latit, lngit, rating));
        }

        return places;
    }
    public async Task<PlaceDetailDto?> GetPlaceDetailsAsync(string placeId, CancellationToken ct)
{
    var url = $"https://places.googleapis.com/v1/places/{placeId}";

    using var req = new HttpRequestMessage(HttpMethod.Get, url);
    req.Headers.Add("X-Goog-Api-Key", _apiKey);

    // Only request fields we actually need for the detail page
    req.Headers.Add("X-Goog-FieldMask",
        "id,displayName,formattedAddress,location,rating,googleMapsUri,types");

    using var res = await _http.SendAsync(req, ct);
    res.EnsureSuccessStatusCode();

    var json = await res.Content.ReadAsStringAsync(ct);
    using var doc = JsonDocument.Parse(json);

    var root = doc.RootElement;

    var id = root.GetProperty("id").GetString() ?? placeId;
    var name = root.GetProperty("displayName").GetProperty("text").GetString() ?? "(Unnamed)";
    var address = root.TryGetProperty("formattedAddress", out var addrEl) ? addrEl.GetString() : null;

    var loc = root.GetProperty("location");
    var lat = loc.GetProperty("latitude").GetDouble();
    var lng = loc.GetProperty("longitude").GetDouble();

    double? rating = null;
    if (root.TryGetProperty("rating", out var rEl) && rEl.ValueKind == JsonValueKind.Number)
        rating = rEl.GetDouble();

    var mapsUri = root.TryGetProperty("googleMapsUri", out var uriEl) ? uriEl.GetString() : null;

    var types = new List<string>();
    if (root.TryGetProperty("types", out var typesEl) && typesEl.ValueKind == JsonValueKind.Array)
        types.AddRange(typesEl.EnumerateArray().Select(x => x.GetString() ?? "").Where(x => x.Length > 0));

    return new PlaceDetailDto(id, name, address, lat, lng, rating, mapsUri, types);
}

}

