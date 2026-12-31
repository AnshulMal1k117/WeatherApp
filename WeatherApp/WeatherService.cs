using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WeatherApp
{
    public enum TemperatureUnit
    {
        Celsius,
        Fahrenheit
    }

    public sealed record WeatherData(
        string City,
        string Country,
        double TemperatureCelsius,
        string Description,
        int HumidityPercent,
        int PressureHpa,
        double FeelsLikeCelsius = 0,
        double? TempMinCelsius = null,
        double? TempMaxCelsius = null,
        double? WindSpeedMps = null,
        int? VisibilityMeters = null,
        int? CloudinessPercent = null,
        string ConditionMain = "",
        DateTimeOffset? ObservedAtUtc = null,
        int? TimezoneOffsetSeconds = null);

    public sealed class WeatherService
    {
        public const string ApiKeyEnvVar = "OPENWEATHERMAP_API_KEY";
        public const string ApiBaseUrl = "https://api.openweathermap.org/data/2.5/weather";
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

        public static readonly string[] SupportedLanguages =
        {
            "en", "ru", "fr", "es", "ja", "ko", "zh_cn"
        };

        private static readonly HttpClient SharedHttpClient = new()
        {
            Timeout = Timeout.InfiniteTimeSpan
        };

        private readonly HttpClient _httpClient;
        private readonly TimeSpan _requestTimeout;

        public WeatherService(HttpClient? httpClient = null, TimeSpan? requestTimeout = null)
        {
            _httpClient = httpClient ?? SharedHttpClient;
            _requestTimeout = requestTimeout ?? DefaultTimeout;
        }

        public static string GetApiKey()
        {
            string? apiKey = Environment.GetEnvironmentVariable(ApiKeyEnvVar);
            return ValidateApiKey(apiKey);
        }

        public static bool HasConfiguredApiKey()
        {
            string? apiKey = Environment.GetEnvironmentVariable(ApiKeyEnvVar);
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return false;
            }

            string trimmed = apiKey.Trim();
            return !trimmed.Equals("YOUR_OPENWEATHERMAP_API_KEY", StringComparison.OrdinalIgnoreCase) &&
                   !trimmed.Equals("your_openweathermap_api_key_here", StringComparison.OrdinalIgnoreCase);
        }

        public static string ValidateApiKey(string? apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey) ||
                apiKey.Trim().Equals("YOUR_OPENWEATHERMAP_API_KEY", StringComparison.OrdinalIgnoreCase) ||
                apiKey.Trim().Equals("your_openweathermap_api_key_here", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Missing API key. Set the {ApiKeyEnvVar} environment variable to a valid OpenWeatherMap API key.");
            }

            return apiKey.Trim();
        }

        public static double ConvertTemperature(double celsius, TemperatureUnit unit) =>
            unit == TemperatureUnit.Fahrenheit
                ? Math.Round(celsius * 9.0 / 5.0 + 32.0, 1)
                : Math.Round(celsius, 1);

        public static string FormatTemperature(double celsius, TemperatureUnit unit, string format = "0.#")
        {
            double value = ConvertTemperature(celsius, unit);
            string suffix = unit == TemperatureUnit.Fahrenheit ? "°F" : "°C";
            return $"{value.ToString(format)} {suffix}";
        }

        public static string FormatWindSpeed(double? speedMps, TemperatureUnit unit)
        {
            if (speedMps is null || !double.IsFinite(speedMps.Value))
            {
                return "—";
            }

            if (unit == TemperatureUnit.Fahrenheit)
            {
                double mph = speedMps.Value * 2.23693629;
                return $"{mph:0.#} mph";
            }

            double kmh = speedMps.Value * 3.6;
            return $"{kmh:0.#} km/h";
        }

        public static string FormatVisibility(int? visibilityMeters, TemperatureUnit unit)
        {
            if (visibilityMeters is null || visibilityMeters.Value < 0)
            {
                return "—";
            }

            if (unit == TemperatureUnit.Fahrenheit)
            {
                double miles = visibilityMeters.Value / 1609.344;
                return $"{miles:0.#} mi";
            }

            double km = visibilityMeters.Value / 1000.0;
            return $"{km:0.#} km";
        }

        public static string BuildApiUrl(string city, string language, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ArgumentException("City name cannot be empty.", nameof(city));
            }

            string normalizedLanguage = string.IsNullOrWhiteSpace(language) ? "en" : language.Trim();
            string validatedKey = ValidateApiKey(apiKey);

            string encodedCity = Uri.EscapeDataString(city.Trim());
            string encodedLanguage = Uri.EscapeDataString(normalizedLanguage);
            string encodedKey = Uri.EscapeDataString(validatedKey);

            return $"{ApiBaseUrl}?lang={encodedLanguage}&q={encodedCity}&appid={encodedKey}&units=metric";
        }

        public async Task<WeatherData> FetchWeatherAsync(
            string city,
            string language,
            string apiKey,
            CancellationToken cancellationToken = default)
        {
            string apiUrl = BuildApiUrl(city, language, apiKey);

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            if (_requestTimeout > TimeSpan.Zero && _requestTimeout != Timeout.InfiniteTimeSpan)
            {
                timeoutCts.CancelAfter(_requestTimeout);
            }

            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync(apiUrl, timeoutCts.Token);
                if (!response.IsSuccessStatusCode)
                {
                    int statusCode = (int)response.StatusCode;
                    string message = statusCode switch
                    {
                        401 => "Invalid API key (401). Verify your OPENWEATHERMAP_API_KEY environment variable.",
                        404 => $"City \"{city.Trim()}\" was not found (404). Check the spelling and try again.",
                        429 => "Weather API rate limit reached (429). Please wait a moment and try again.",
                        _ => $"Failed to fetch weather data. Status Code: {statusCode} ({response.StatusCode})"
                    };
                    throw new HttpRequestException(message, inner: null, statusCode: response.StatusCode);
                }

                string jsonResponse = await response.Content.ReadAsStringAsync(timeoutCts.Token);
                return ParseWeatherResponse(jsonResponse);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException(
                    $"Weather request timed out after {(int)Math.Ceiling(_requestTimeout.TotalSeconds)} seconds. Please try again.");
            }
        }

        public static WeatherData ParseWeatherResponse(string jsonResponse)
        {
            if (string.IsNullOrWhiteSpace(jsonResponse))
            {
                throw new InvalidDataException("Weather API returned an empty response.");
            }

            JObject data;
            try
            {
                data = JObject.Parse(jsonResponse);
            }
            catch (JsonReaderException ex)
            {
                throw new InvalidDataException("Weather API returned invalid JSON.", ex);
            }

            string? city = data["name"]?.Value<string>();
            JToken? main = data["main"];
            double? temp = main?["temp"]?.Value<double>();
            int? humidity = main?["humidity"]?.Value<int>();
            int? pressure = main?["pressure"]?.Value<int>();
            JToken? firstWeather = data["weather"]?.First;
            string? description = firstWeather?["description"]?.Value<string>();
            string? conditionMain = firstWeather?["main"]?.Value<string>();
            string? country = data["sys"]?["country"]?.Value<string>();

            if (string.IsNullOrWhiteSpace(city) ||
                temp is null ||
                humidity is null ||
                pressure is null ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(country))
            {
                throw new InvalidDataException("Weather API response is missing expected fields.");
            }

            double feelsLike = main?["feels_like"]?.Value<double>() ?? temp.Value;
            double? tempMin = main?["temp_min"]?.Value<double>();
            double? tempMax = main?["temp_max"]?.Value<double>();
            double? windSpeed = data["wind"]?["speed"]?.Value<double>();
            int? visibility = data["visibility"]?.Value<int>();
            int? cloudiness = data["clouds"]?["all"]?.Value<int>();
            int? timezoneOffset = data["timezone"]?.Value<int>();
            long? dtUnix = data["dt"]?.Value<long>();

            DateTimeOffset? observedAtUtc = dtUnix is > 0
                ? DateTimeOffset.FromUnixTimeSeconds(dtUnix.Value)
                : null;

            return new WeatherData(
                City: city.Trim(),
                Country: country.Trim(),
                TemperatureCelsius: temp.Value,
                Description: description.Trim(),
                HumidityPercent: Math.Clamp(humidity.Value, 0, 100),
                PressureHpa: pressure.Value,
                FeelsLikeCelsius: feelsLike,
                TempMinCelsius: tempMin,
                TempMaxCelsius: tempMax,
                WindSpeedMps: windSpeed,
                VisibilityMeters: visibility,
                CloudinessPercent: cloudiness is null ? null : Math.Clamp(cloudiness.Value, 0, 100),
                ConditionMain: conditionMain?.Trim() ?? string.Empty,
                ObservedAtUtc: observedAtUtc,
                TimezoneOffsetSeconds: timezoneOffset);
        }
    }
}
