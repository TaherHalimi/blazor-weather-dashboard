using System.Globalization;
using System.Text.Json;

namespace WeatherDashboard.Services;

public record City(string Name, string Country, double Latitude, double Longitude);

public record CurrentWeather(DateTime Time, double Temperature, int WeatherCode, double WindSpeed);

public record DailyForecast(DateOnly Date, int WeatherCode, double TempMax, double TempMin);

public record WeatherReport(City City, CurrentWeather Current, IReadOnlyList<DailyForecast> Daily);

// Open-Meteo client: geocoding, then forecast. No API key needed.
public class WeatherService(HttpClient http)
{
    public async Task<WeatherReport?> GetWeatherAsync(string cityName, CancellationToken ct = default)
    {
        var geoJson = await http.GetStringAsync(
            $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(cityName)}&count=1", ct);
        var city = ParseCity(geoJson);
        if (city is null) return null;

        var url = FormattableString.Invariant(
            $"https://api.open-meteo.com/v1/forecast?latitude={city.Latitude}&longitude={city.Longitude}&current=temperature_2m,weather_code,wind_speed_10m&daily=weather_code,temperature_2m_max,temperature_2m_min&forecast_days=7&timezone=auto");
        var forecastJson = await http.GetStringAsync(url, ct);
        return ParseForecast(city, forecastJson);
    }

    // Returns null when Open-Meteo finds no place with that name.
    public static City? ParseCity(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
            return null;

        var first = results[0];
        return new City(
            first.GetProperty("name").GetString() ?? "",
            first.TryGetProperty("country", out var country) ? country.GetString() ?? "" : "",
            first.GetProperty("latitude").GetDouble(),
            first.GetProperty("longitude").GetDouble());
    }

    public static WeatherReport ParseForecast(City city, string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var cur = root.GetProperty("current");
        var current = new CurrentWeather(
            DateTime.Parse(cur.GetProperty("time").GetString()!, CultureInfo.InvariantCulture),
            cur.GetProperty("temperature_2m").GetDouble(),
            cur.GetProperty("weather_code").GetInt32(),
            cur.GetProperty("wind_speed_10m").GetDouble());

        var daily = root.GetProperty("daily");
        var dates = daily.GetProperty("time");
        var codes = daily.GetProperty("weather_code");
        var maxs = daily.GetProperty("temperature_2m_max");
        var mins = daily.GetProperty("temperature_2m_min");

        var days = new List<DailyForecast>();
        for (int i = 0; i < dates.GetArrayLength(); i++)
        {
            days.Add(new DailyForecast(
                DateOnly.Parse(dates[i].GetString()!, CultureInfo.InvariantCulture),
                codes[i].GetInt32(),
                maxs[i].GetDouble(),
                mins[i].GetDouble()));
        }

        return new WeatherReport(city, current, days);
    }

    // WMO weather interpretation codes, as used by Open-Meteo.
    public static string Describe(int code) => code switch
    {
        0 => "Clear sky",
        1 or 2 or 3 => "Partly cloudy",
        45 or 48 => "Fog",
        >= 51 and <= 57 => "Drizzle",
        >= 61 and <= 67 => "Rain",
        >= 71 and <= 77 => "Snow",
        >= 80 and <= 82 => "Rain showers",
        85 or 86 => "Snow showers",
        >= 95 and <= 99 => "Thunderstorm",
        _ => "Unknown"
    };
}
