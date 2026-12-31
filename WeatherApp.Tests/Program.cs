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
  "dt": 1712851200,
  "timezone": -14400,
  "visibility": 10000,
  "main": { "temp": 21.5, "feels_like": 20.8, "temp_min": 18.2, "temp_max": 24.0, "humidity": 60, "pressure": 1013 },
  "wind": { "speed": 4.5 },
  "clouds": { "all": 25 },
  "weather": [ { "main": "Clear", "description": "clear sky" } ],
  "sys": { "country": "US" }
}
""";

const string minimalJson = """
{
  "name": "Tokyo",
  "main": { "temp": 15.0, "humidity": 50, "pressure": 1018 },
  "weather": [ { "description": "light clouds" } ],
  "sys": { "country": "JP" }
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
        AssertEqual(false, WeatherService.HasConfiguredApiKey(), "HasConfiguredApiKey should be false when unset");

        Environment.SetEnvironmentVariable(WeatherService.ApiKeyEnvVar, "env-key-456");
        AssertEqual("env-key-456", WeatherService.GetApiKey(), "Should read env var");
        AssertEqual(true, WeatherService.HasConfiguredApiKey(), "HasConfiguredApiKey should be true when set");
    }
    finally
    {
        Environment.SetEnvironmentVariable(WeatherService.ApiKeyEnvVar, previous);
    }
});

RunTest("ParseWeatherResponse parses rich OpenWeatherMap fields and handles minimal payloads", () =>
{
    WeatherData result = WeatherService.ParseWeatherResponse(sampleJson);
    AssertEqual("New York", result.City, "City mismatch");
    AssertEqual("US", result.Country, "Country mismatch");
    AssertEqual(21.5, result.TemperatureCelsius, "Temperature mismatch");
    AssertEqual(20.8, result.FeelsLikeCelsius, "Feels like mismatch");
    AssertEqual(18.2, result.TempMinCelsius, "Temp min mismatch");
    AssertEqual(24.0, result.TempMaxCelsius, "Temp max mismatch");
    AssertEqual("clear sky", result.Description, "Description mismatch");
    AssertEqual("Clear", result.ConditionMain, "ConditionMain mismatch");
    AssertEqual(60, result.HumidityPercent, "Humidity mismatch");
    AssertEqual(1013, result.PressureHpa, "Pressure mismatch");
    AssertEqual(4.5, result.WindSpeedMps, "Wind speed mismatch");
    AssertEqual(10000, result.VisibilityMeters, "Visibility mismatch");
    AssertEqual(25, result.CloudinessPercent, "Cloudiness mismatch");
    AssertEqual(-14400, result.TimezoneOffsetSeconds, "Timezone offset mismatch");
    if (result.ObservedAtUtc is null)
        throw new Exception("ObservedAtUtc should be parsed from dt");

    WeatherData minimal = WeatherService.ParseWeatherResponse(minimalJson);
    AssertEqual("Tokyo", minimal.City, "Minimal city mismatch");
    AssertEqual(15.0, minimal.FeelsLikeCelsius, "FeelsLike should fall back to TemperatureCelsius");
    AssertEqual((double?)null, minimal.WindSpeedMps, "Optional wind speed should be null");
    AssertEqual((int?)null, minimal.VisibilityMeters, "Optional visibility should be null");
});

RunTest("Temperature, wind speed, and visibility formatters support Celsius and Fahrenheit", () =>
{
    AssertEqual(0.0, WeatherService.ConvertTemperature(0, TemperatureUnit.Celsius), "0C mismatch");
    AssertEqual(32.0, WeatherService.ConvertTemperature(0, TemperatureUnit.Fahrenheit), "0C to F mismatch");
    AssertEqual(68.0, WeatherService.ConvertTemperature(20, TemperatureUnit.Fahrenheit), "20C to F mismatch");
    AssertEqual("21.5 °C", WeatherService.FormatTemperature(21.5, TemperatureUnit.Celsius), "Format C mismatch");
    AssertEqual("70.7 °F", WeatherService.FormatTemperature(21.5, TemperatureUnit.Fahrenheit), "Format F mismatch");
    AssertEqual("18 km/h", WeatherService.FormatWindSpeed(5.0, TemperatureUnit.Celsius), "Wind km/h mismatch");
    AssertEqual("11.2 mph", WeatherService.FormatWindSpeed(5.0, TemperatureUnit.Fahrenheit), "Wind mph mismatch");
    AssertEqual("—", WeatherService.FormatWindSpeed(null, TemperatureUnit.Celsius), "Null wind speed mismatch");
    AssertEqual("10 km", WeatherService.FormatVisibility(10000, TemperatureUnit.Celsius), "Visibility km mismatch");
    AssertEqual("6.2 mi", WeatherService.FormatVisibility(10000, TemperatureUnit.Fahrenheit), "Visibility mi mismatch");
    AssertEqual("—", WeatherService.FormatVisibility(null, TemperatureUnit.Celsius), "Null visibility mismatch");
});

RunTest("ParseWeatherResponse rejects invalid or incomplete JSON", () =>
{
    AssertThrows<InvalidDataException>(() => WeatherService.ParseWeatherResponse(""), "Empty JSON should throw");
    AssertThrows<InvalidDataException>(() => WeatherService.ParseWeatherResponse("{not json"), "Malformed JSON should throw");
    AssertThrows<InvalidDataException>(() => WeatherService.ParseWeatherResponse("{\"name\":\"Paris\"}"), "Incomplete JSON should throw");
});

await RunTestAsync("FetchWeatherAsync handles success and descriptive HTTP errors", async () =>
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

    var notFoundService = new WeatherService(new HttpClient(new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound))));
    bool threw404 = false;
    try { await notFoundService.FetchWeatherAsync("NoSuchCity", "en", "test-key"); }
    catch (HttpRequestException ex) when (ex.Message.Contains("404", StringComparison.Ordinal)) { threw404 = true; }
    if (!threw404) throw new Exception("Expected HttpRequestException mentioning 404");

    var unauthService = new WeatherService(new HttpClient(new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized))));
    bool threw401 = false;
    try { await unauthService.FetchWeatherAsync("London", "en", "bad-key"); }
    catch (HttpRequestException ex) when (ex.Message.Contains("401", StringComparison.Ordinal)) { threw401 = true; }
    if (!threw401) throw new Exception("Expected HttpRequestException mentioning 401");

    var rateLimitService = new WeatherService(new HttpClient(new StubHttpMessageHandler(_ => new HttpResponseMessage((HttpStatusCode)429))));
    bool threw429 = false;
    try { await rateLimitService.FetchWeatherAsync("London", "en", "test-key"); }
    catch (HttpRequestException ex) when (ex.Message.Contains("429", StringComparison.Ordinal)) { threw429 = true; }
    if (!threw429) throw new Exception("Expected HttpRequestException mentioning 429");
});

await RunTestAsync("FetchWeatherAsync enforces request timeout and honors caller cancellation", async () =>
{
    var slowHandler = new DelayedHttpMessageHandler(TimeSpan.FromSeconds(5));
    var timeoutService = new WeatherService(new HttpClient(slowHandler), TimeSpan.FromMilliseconds(100));

    bool threwTimeout = false;
    try
    {
        await timeoutService.FetchWeatherAsync("London", "en", "test-key");
    }
    catch (TimeoutException)
    {
        threwTimeout = true;
    }
    if (!threwTimeout)
        throw new Exception("Expected TimeoutException when request exceeds timeout");

    using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(60));
    var cancelService = new WeatherService(new HttpClient(slowHandler), TimeSpan.FromSeconds(10));
    bool threwCanceled = false;
    try
    {
        await cancelService.FetchWeatherAsync("London", "en", "test-key", cts.Token);
    }
    catch (OperationCanceledException)
    {
        threwCanceled = true;
    }
    if (!threwCanceled)
        throw new Exception("Expected OperationCanceledException when caller cancels");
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

sealed class DelayedHttpMessageHandler(TimeSpan delay) : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await Task.Delay(delay, cancellationToken);
        return new HttpResponseMessage(HttpStatusCode.OK);
    }
}
