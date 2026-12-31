using System.Net;
using System.Text;
using WeatherApp;

var passed = 0;

void RunTest(string name, Action test)
{
    test();
    passed++;
    Console.WriteLine($"PASS: {name}");
}

async Task RunTestAsync(string name, Func<Task> test)
{
    await test();
    passed++;
    Console.WriteLine($"PASS: {name}");
}

void AssertEqual<T>(T expected, T actual, string message)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new Exception($"{message}. Expected: '{expected}', Actual: '{actual}'");
    }
}

void AssertThrows<TException>(Action action, string message) where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new Exception($"{message}. Expected exception {typeof(TException).Name} was not thrown.");
}

const string UriSchemeHttps = "https";

const string sampleJson = """
{
  "name": "New York",
  "main": { "temp": 21.5, "humidity": 60, "pressure": 1013 },
  "weather": [ { "description": "clear sky" } ],
  "sys": { "country": "US" }
}
""";

RunTest("BuildApiUrl uses HTTPS and escapes query parameters", () =>
{
    string url = WeatherService.BuildApiUrl("New York", "ko", "test-key-123");
    if (!url.StartsWith("https://api.openweathermap.org/data/2.5/weather?", StringComparison.Ordinal))
        throw new Exception($"URL must use HTTPS OpenWeatherMap endpoint: {url}");
    if (!url.Contains("q=New%20York", StringComparison.Ordinal))
        throw new Exception($"City was not URL-encoded: {url}");
    if (!url.Contains("lang=ko", StringComparison.Ordinal))
        throw new Exception($"Language missing: {url}");
    if (!url.Contains("units=metric", StringComparison.Ordinal))
        throw new Exception($"Units missing: {url}");
    if (!url.Contains("appid=test-key-123", StringComparison.Ordinal))
        throw new Exception($"API key missing: {url}");
});

RunTest("BuildApiUrl rejects empty city and placeholder API key", () =>
{
    AssertThrows<ArgumentException>(() => WeatherService.BuildApiUrl("   ", "en", "valid-key"), "Empty city should throw");
    AssertThrows<InvalidOperationException>(() => WeatherService.BuildApiUrl("London", "en", "YOUR_OPENWEATHERMAP_API_KEY"), "Placeholder key should throw");
    AssertThrows<InvalidOperationException>(() => WeatherService.BuildApiUrl("London", "en", ""), "Empty key should throw");
});

RunTest("GetApiKey reads environment variable and rejects missing value", () =>
{
    string? previous = Environment.GetEnvironmentVariable(WeatherService.ApiKeyEnvVar);
    try
    {
        Environment.SetEnvironmentVariable(WeatherService.ApiKeyEnvVar, null);
        AssertThrows<InvalidOperationException>(() => WeatherService.GetApiKey(), "Unset env var should throw");

        Environment.SetEnvironmentVariable(WeatherService.ApiKeyEnvVar, "env-key-456");
        AssertEqual("env-key-456", WeatherService.GetApiKey(), "Should read env var");
    }
    finally
    {
        Environment.SetEnvironmentVariable(WeatherService.ApiKeyEnvVar, previous);
    }
});

RunTest("ParseWeatherResponse parses valid OpenWeatherMap payload", () =>
{
    WeatherData result = WeatherService.ParseWeatherResponse(sampleJson);
    AssertEqual("New York", result.City, "City mismatch");
    AssertEqual("US", result.Country, "Country mismatch");
    AssertEqual(21.5, result.TemperatureCelsius, "Temperature mismatch");
    AssertEqual("clear sky", result.Description, "Description mismatch");
    AssertEqual(60, result.HumidityPercent, "Humidity mismatch");
    AssertEqual(1013, result.PressureHpa, "Pressure mismatch");
});

RunTest("ParseWeatherResponse rejects invalid or incomplete JSON", () =>
{
    AssertThrows<InvalidDataException>(() => WeatherService.ParseWeatherResponse(""), "Empty JSON should throw");
    AssertThrows<InvalidDataException>(() => WeatherService.ParseWeatherResponse("{not json"), "Malformed JSON should throw");
    AssertThrows<InvalidDataException>(() => WeatherService.ParseWeatherResponse("{\"name\":\"Paris\"}"), "Incomplete JSON should throw");
});

await RunTestAsync("FetchWeatherAsync handles success and HTTP error responses", async () =>
{
    var okHandler = new StubHttpMessageHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(sampleJson, Encoding.UTF8, "application/json")
        });

    var service = new WeatherService(new HttpClient(okHandler));
    WeatherData weather = await service.FetchWeatherAsync("New York", "en", "test-key");
    AssertEqual("New York", weather.City, "Fetched city mismatch");
    AssertEqual(UriSchemeHttps, okHandler.LastRequestUri?.Scheme, "Request must use HTTPS");

    var errorHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
    var errorService = new WeatherService(new HttpClient(errorHandler));
    bool threw = false;
    try
    {
        await errorService.FetchWeatherAsync("NoSuchCity", "en", "test-key");
    }
    catch (HttpRequestException ex) when (ex.Message.Contains("404", StringComparison.Ordinal))
    {
        threw = true;
    }

    if (!threw)
        throw new Exception("Expected HttpRequestException mentioning 404");
});

Console.WriteLine($"All {passed} tests passed.");

sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
{
    public Uri? LastRequestUri { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequestUri = request.RequestUri;
        return Task.FromResult(responder(request));
    }
}
