using System.Text.Json;
using HikingTrailApi.DTO;
using Microsoft.Extensions.Options;

namespace HikingTrailApi.Services;

public sealed class GoogleWeatherClient
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    public GoogleWeatherClient(HttpClient http, IOptions<Options.GoogleMapsOptions> options)
    {
        _http = http;
        _apiKey = options.Value.ApiKey;
    }

    public async Task<WeatherResponseDto> GetWeatherAsync(
        double lat,
        double lng,
        int days,
        string unitsSystem,
        CancellationToken ct)
    {
        days = Math.Clamp(days, 1, 10);
        unitsSystem = string.IsNullOrWhiteSpace(unitsSystem) ? "METRIC" : unitsSystem;

        var currentUrl =
            $"https://weather.googleapis.com/v1/currentConditions:lookup" +
            $"?key={_apiKey}" +
            $"&location.latitude={lat}" +
            $"&location.longitude={lng}" +
            $"&unitsSystem={unitsSystem}";

        var daysUrl =
            $"https://weather.googleapis.com/v1/forecast/days:lookup" +
            $"?key={_apiKey}" +
            $"&location.latitude={lat}" +
            $"&location.longitude={lng}" +
            $"&days={days}" +
            $"&unitsSystem={unitsSystem}";

        using var currentRes = await _http.GetAsync(currentUrl, ct);
        currentRes.EnsureSuccessStatusCode();
        var currentJson = await currentRes.Content.ReadAsStringAsync(ct);

        using var daysRes = await _http.GetAsync(daysUrl, ct);
        daysRes.EnsureSuccessStatusCode();
        var daysJson = await daysRes.Content.ReadAsStringAsync(ct);

        var current = ParseCurrent(currentJson);
        var daily = ParseDaily(daysJson);

        return new WeatherResponseDto(
            Latitude: lat,
            Longitude: lng,
            UnitsSystem: unitsSystem,
            Current: current,
            Daily: daily
        );
    }

    // private static WeatherCurrentDto? ParseCurrent(string json)
    // {
    //     using var doc = JsonDocument.Parse(json);
    //     var root = doc.RootElement;

    //     // The response structure is documented in currentConditions.lookup. :contentReference[oaicite:2]{index=2}
    //     // We'll be defensive because fields may vary / be nested.

    //     string time =
    //         root.TryGetProperty("currentTime", out var ct) ? (ct.GetString() ?? "") :
    //         root.TryGetProperty("time", out var t) ? (t.GetString() ?? "") :
    //         "";

    //     double? tempC = TryFindNumber(root, "temperature");
    //     double? feelsC = TryFindNumber(root, "feelsLikeTemperature");
    //     double? windKph = TryFindNumber(root, "windSpeed");
    //     int? weatherCode = TryFindInt(root, "weatherCode");
        

    //     return new WeatherCurrentDto(time, tempC, feelsC, windKph, weatherCode);
    // }
    private static WeatherCurrentDto? ParseCurrent(string json)
{
    using var doc = JsonDocument.Parse(json);
    var root = doc.RootElement;

    var time = root.TryGetProperty("currentTime", out var ct)
        ? (ct.GetString() ?? "")
        : "";

    // Temperature object: { "unit": "...", "degrees": number } :contentReference[oaicite:4]{index=4}
    double? tempC = TryDegrees(root, "temperature");
    double? feelsC = TryDegrees(root, "feelsLikeTemperature");
    int? weatherCode = TryFindInt(root, "weatherCode");

    // Wind object: wind.speed.value :contentReference[oaicite:5]{index=5}
    double? wind = null;
    if (root.TryGetProperty("wind", out var windEl) &&
        windEl.TryGetProperty("speed", out var speedEl) &&
        speedEl.TryGetProperty("value", out var valEl) &&
        valEl.ValueKind == JsonValueKind.Number)
    {
        wind = valEl.GetDouble(); // unit depends on unitsSystem
    }

    // weatherCondition is an object (you can later map icon/description from it)
    // For now, just leave WeatherCode null unless you want to parse condition code.
    return new WeatherCurrentDto(time, tempC, feelsC, wind, weatherCode= null);
}

private static double? TryDegrees(JsonElement root, string tempField)
{
    if (!root.TryGetProperty(tempField, out var tempObj)) return null;
    if (tempObj.ValueKind != JsonValueKind.Object) return null;
    if (!tempObj.TryGetProperty("degrees", out var deg)) return null;
    return deg.ValueKind == JsonValueKind.Number ? deg.GetDouble() : null;
}


    private static List<WeatherDailyDto> ParseDaily(string json)
{
    using var doc = JsonDocument.Parse(json);
    var root = doc.RootElement;

    var list = new List<WeatherDailyDto>();

    if (!root.TryGetProperty("forecastDays", out var daysEl) || daysEl.ValueKind != JsonValueKind.Array)
        return list;

    foreach (var d in daysEl.EnumerateArray())
    {
        // displayDate: { year, month, day } :contentReference[oaicite:6]{index=6}
        var date = "";
        if (d.TryGetProperty("displayDate", out var dd) && dd.ValueKind == JsonValueKind.Object)
        {
            var y = dd.TryGetProperty("year", out var yy) ? yy.GetInt32() : 0;
            var m = dd.TryGetProperty("month", out var mm) ? mm.GetInt32() : 0;
            var day = dd.TryGetProperty("day", out var dy) ? dy.GetInt32() : 0;

            if (y > 0 && m > 0 && day > 0)
                date = $"{y:D4}-{m:D2}-{day:D2}";
        }

        // maxTemperature/minTemperature are Temperature objects (degrees) :contentReference[oaicite:7]{index=7}
        double? max = TryDegrees(d, "maxTemperature");
        double? min = TryDegrees(d, "minTemperature");

        // precipitation (if present): precipitation.qpf.quantity :contentReference[oaicite:8]{index=8}
        double? precipMm = null;
        if (d.TryGetProperty("daytimeForecast", out var dayPart) &&
            dayPart.TryGetProperty("precipitation", out var prec) &&
            prec.TryGetProperty("qpf", out var qpf) &&
            qpf.TryGetProperty("quantity", out var qty) &&
            qty.ValueKind == JsonValueKind.Number)
        {
            precipMm = qty.GetDouble();
        }
            int? code = TryFindInt(d, "weatherCode");

        list.Add(new WeatherDailyDto(date, max, min, precipMm, code= null));
    }

    return list;
}


    // Helpers: attempt to find a numeric/int field at top-level or one-level nested.
    private static double? TryFindNumber(JsonElement root, string key)
    {
        if (root.TryGetProperty(key, out var el))
        {
            if (el.ValueKind == JsonValueKind.Number) return el.GetDouble();
            // Sometimes values are objects like { "value": 12.3, "unit": "C" }
            if (el.ValueKind == JsonValueKind.Object && el.TryGetProperty("value", out var v) && v.ValueKind == JsonValueKind.Number)
                return v.GetDouble();
        }

        foreach (var prop in root.EnumerateObject())
        {
            if (prop.Value.ValueKind == JsonValueKind.Object &&
                prop.Value.TryGetProperty(key, out var nested) &&
                (nested.ValueKind == JsonValueKind.Number ||
                 (nested.ValueKind == JsonValueKind.Object && nested.TryGetProperty("value", out var nv) && nv.ValueKind == JsonValueKind.Number)))
            {
                if (nested.ValueKind == JsonValueKind.Number) return nested.GetDouble();
                return nested.GetProperty("value").GetDouble();
            }
        }

        return null;
    }

    private static int? TryFindInt(JsonElement root, string key)
    {
        if (root.TryGetProperty(key, out var el))
        {
            if (el.ValueKind == JsonValueKind.Number) return el.GetInt32();
        }

        foreach (var prop in root.EnumerateObject())
        {
            if (prop.Value.ValueKind == JsonValueKind.Object &&
                prop.Value.TryGetProperty(key, out var nested) &&
                nested.ValueKind == JsonValueKind.Number)
            {
                return nested.GetInt32();
            }
        }

        return null;
    }
}
