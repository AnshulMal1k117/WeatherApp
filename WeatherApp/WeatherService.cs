using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WeatherApp
{
    public sealed record WeatherData(
        string City,
        string Country,
        double TemperatureCelsius,
        string Description,
        int HumidityPercent,
        int PressureHpa);

    public sealed class WeatherService
    {
        public const string ApiKeyEnvVar = "OPENWEATHERMAP_API_KEY";
        public const string ApiBaseUrl = "https://api.openweathermap.org/data/2.5/weather";

        public static readonly string[] SupportedLanguages =
        {
            "en", "ru", "fr", "es", "ja", "ko", "zh_cn"
        };

        private static readonly HttpClient SharedHttpClient = new();
        private readonly HttpClient _httpClient;

        public WeatherService(HttpClient? httpClient = null)
        {
            _httpClient = httpClient ?? SharedHttpClient;
        }

        public static string GetApiKey()
        {
            string? apiKey = Environment.GetEnvironmentVariable(ApiKeyEnvVar);
            return ValidateApiKey(apiKey);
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

            using HttpResponseMessage response = await _httpClient.GetAsync(apiUrl, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Failed to fetch weather data. Status Code: {(int)response.StatusCode} ({response.StatusCode})");
            }

            string jsonResponse = await response.Content.ReadAsStringAsync(cancellationToken);
            return ParseWeatherResponse(jsonResponse);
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
            double? temp = data["main"]?["temp"]?.Value<double>();
            int? humidity = data["main"]?["humidity"]?.Value<int>();
            int? pressure = data["main"]?["pressure"]?.Value<int>();
            string? description = data["weather"]?.First?["description"]?.Value<string>();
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

            return new WeatherData(
                City: city,
                Country: country,
                TemperatureCelsius: temp.Value,
                Description: description,
                HumidityPercent: humidity.Value,
                PressureHpa: pressure.Value);
        }
    }
}
