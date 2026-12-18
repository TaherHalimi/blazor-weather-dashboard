using WeatherDashboard.Services;

namespace WeatherDashboard.Tests;

// Parsing only, using saved Open-Meteo responses. No network calls.
public class WeatherServiceTests
{
    private static string Sample(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "SampleData", name));

    [Fact]
    public void ParseCity_ReturnsFirstResult()
    {
        var city = WeatherService.ParseCity(Sample("geocode-berlin.json"));

        Assert.NotNull(city);
        Assert.Equal("Berlin", city.Name);
        Assert.Equal("Germany", city.Country);
        Assert.Equal(52.52437, city.Latitude, 5);
        Assert.Equal(13.41053, city.Longitude, 5);
    }

    [Fact]
    public void ParseCity_ReturnsNull_WhenNoResults()
    {
        Assert.Null(WeatherService.ParseCity("{\"generationtime_ms\": 0.5}"));
    }

    [Fact]
    public void ParseForecast_ReadsCurrentWeather()
    {
        var city = new City("Berlin", "Germany", 52.52, 13.41);

        var report = WeatherService.ParseForecast(city, Sample("forecast-berlin.json"));

        Assert.Equal(new DateTime(2026, 12, 18, 11, 0, 0), report.Current.Time);
        Assert.Equal(3.4, report.Current.Temperature, 3);
        Assert.Equal(61, report.Current.WeatherCode);
        Assert.Equal(14.2, report.Current.WindSpeed, 3);
    }

    [Fact]
    public void ParseForecast_ReadsSevenDailyRows()
    {
        var city = new City("Berlin", "Germany", 52.52, 13.41);

        var report = WeatherService.ParseForecast(city, Sample("forecast-berlin.json"));

        Assert.Equal(7, report.Daily.Count);
        var first = report.Daily[0];
        Assert.Equal(new DateOnly(2026, 12, 18), first.Date);
        Assert.Equal(61, first.WeatherCode);
        Assert.Equal(4.1, first.TempMax, 3);
        Assert.Equal(1.2, first.TempMin, 3);
        Assert.Equal(new DateOnly(2026, 12, 24), report.Daily[6].Date);
    }

    [Theory]
    [InlineData(0, "Clear sky")]
    [InlineData(2, "Partly cloudy")]
    [InlineData(45, "Fog")]
    [InlineData(61, "Rain")]
    [InlineData(71, "Snow")]
    [InlineData(95, "Thunderstorm")]
    [InlineData(999, "Unknown")]
    public void Describe_MapsWeatherCodes(int code, string expected)
    {
        Assert.Equal(expected, WeatherService.Describe(code));
    }
}
