# Blazor Weather Dashboard

A small Blazor Web App (.NET 10, interactive server rendering). Type a city, and it shows the current weather and a 7-day forecast.

Data comes from [Open-Meteo](https://open-meteo.com/): the free geocoding and forecast APIs. No API key is needed.

## What it does

- Type a city name and press Search.
- Shows the first geocoding match (name and country), current temperature, conditions, and wind speed.
- Shows a 7-day table with conditions and daily high and low.
- Temperatures are in °C, wind in km/h, and times in the city's local timezone (`timezone=auto`).

Simple choices made on purpose:

- Only the first geocoding match is used, so an ambiguous name picks Open-Meteo's top result.
- No caching, no saved searches, no unit switch.

## Project layout

- `Services/WeatherService.cs`: the typed `HttpClient` service, the models, and the JSON parsing.
- `Components/Pages/Home.razor`: the dashboard page.
- `tests/WeatherDashboard.Tests/`: xUnit tests for the parsing code.
- `tests/WeatherDashboard.Tests/SampleData/`: saved Open-Meteo-shaped JSON used by the tests.

## How to run

Requires the .NET 10 SDK.

```powershell
dotnet run --project WeatherDashboard.csproj
```

Then open the URL it prints (for example `https://localhost:5001`).

## How to test

```powershell
dotnet test
```

The tests parse saved sample JSON only. They make no network calls. The sample files are hand-written in the shape of Open-Meteo's responses, not captured from a live call.

## Notes

- `tests/` is excluded from the web project's compile so the test code stays out of the app.
- No secrets are stored in this repository.
