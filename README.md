# WeatherApp

A Windows Forms weather desktop app built with C# (.NET 8) and the OpenWeatherMap API.

## Prerequisites

- Windows with the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or newer SDK targeting `net8.0-windows`)
- An [OpenWeatherMap API key](https://openweathermap.org/api)

## Configuration

Set the `OPENWEATHERMAP_API_KEY` environment variable (see [.env.example](.env.example)):

```powershell
$env:OPENWEATHERMAP_API_KEY = "your_actual_api_key"
```

## Build, Run, and Test

```powershell
dotnet build WeatherApp/WeatherApp.csproj
dotnet run --project WeatherApp/WeatherApp.csproj
dotnet run --project WeatherApp.Tests/WeatherApp.Tests.csproj
```
