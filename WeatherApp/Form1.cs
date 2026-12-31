using System.Globalization;

namespace WeatherApp
{
    public partial class MainForm : Form
    {
        private readonly WeatherService _weatherService = new();
        private TemperatureUnit _unit = TemperatureUnit.Celsius;
        private WeatherData? _lastWeather;
        private CancellationTokenSource? _searchCts;

        public MainForm()
        {
            InitializeComponent();

            cboLanguage.Items.AddRange(WeatherService.SupportedLanguages);
            cboLanguage.SelectedIndex = 0;

            ApplyUnitButtonStyles();

            if (!WeatherService.HasConfiguredApiKey())
            {
                ShowInfoBanner($"Set {WeatherService.ApiKeyEnvVar} in your environment to enable live weather lookups.", showProgress: false);
            }
        }

        private async void btnGetWeather_Click(object? sender, EventArgs e)
        {
            string city = txtCity.Text.Trim();
            string language = cboLanguage.SelectedItem?.ToString() ?? "en";

            if (string.IsNullOrEmpty(city))
            {
                ShowErrorBanner("Enter a city name to search (for example, Seattle, Tokyo, or London).");
                txtCity.Focus();
                return;
            }

            _searchCts?.Cancel();
            _searchCts?.Dispose();
            var cts = new CancellationTokenSource();
            _searchCts = cts;

            SetLoadingState(true, city);

            try
            {
                string apiKey = WeatherService.GetApiKey();
                WeatherData weather = await _weatherService.FetchWeatherAsync(city, language, apiKey, cts.Token);
                if (cts.IsCancellationRequested || IsDisposed)
                {
                    return;
                }

                _lastWeather = weather;
                DisplayWeather(weather);
                HideBanner();
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
                // Superseded by a newer search or window close.
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or HttpRequestException or TimeoutException or InvalidDataException)
            {
                if (!IsDisposed)
                {
                    ShowErrorBanner(ex.Message);
                }
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    ShowErrorBanner("Unable to load weather right now. Check your network connection and try again.");
                }
            }
            finally
            {
                if (_searchCts == cts && !IsDisposed)
                {
                    SetLoadingState(false, city);
                }
            }
        }

        private void btnUnitC_Click(object? sender, EventArgs e) => SetUnit(TemperatureUnit.Celsius);

        private void btnUnitF_Click(object? sender, EventArgs e) => SetUnit(TemperatureUnit.Fahrenheit);

        private void btnDismissBanner_Click(object? sender, EventArgs e) => HideBanner();

        private void SetUnit(TemperatureUnit unit)
        {
            if (_unit == unit)
            {
                return;
            }

            _unit = unit;
            ApplyUnitButtonStyles();

            if (_lastWeather is not null)
            {
                DisplayWeather(_lastWeather);
            }
        }

        private void ApplyUnitButtonStyles()
        {
            StyleUnitButton(btnUnitC, _unit == TemperatureUnit.Celsius);
            StyleUnitButton(btnUnitF, _unit == TemperatureUnit.Fahrenheit);
        }

        private static void StyleUnitButton(Button button, bool active)
        {
            if (active)
            {
                button.BackColor = WeatherPalette.AccentSoft;
                button.ForeColor = WeatherPalette.Accent;
                button.FlatAppearance.BorderColor = WeatherPalette.AccentBorder;
                button.FlatAppearance.BorderSize = 1;
            }
            else
            {
                button.BackColor = WeatherPalette.WindowBg;
                button.ForeColor = WeatherPalette.InkSecondary;
                button.FlatAppearance.BorderColor = WeatherPalette.Border;
                button.FlatAppearance.BorderSize = 1;
            }
        }

        private void SetLoadingState(bool loading, string city)
        {
            btnGetWeather.Enabled = !loading;
            btnGetWeather.Text = loading ? "Loading..." : "Search";
            UseWaitCursor = false;

            if (loading)
            {
                ShowInfoBanner($"Fetching weather for {city}...", showProgress: true);
            }
        }

        private void ShowInfoBanner(string message, bool showProgress)
        {
            pnlBanner.CardColor = WeatherPalette.AccentSoft;
            pnlBanner.BorderColor = WeatherPalette.AccentBorder;
            lblBannerText.ForeColor = WeatherPalette.Accent;
            lblBannerText.Text = message;
            prgLoading.Visible = showProgress;
            btnDismissBanner.Visible = !showProgress;
            pnlBanner.Visible = true;
        }

        private void ShowErrorBanner(string message)
        {
            pnlBanner.CardColor = WeatherPalette.ErrorBg;
            pnlBanner.BorderColor = WeatherPalette.ErrorBorder;
            lblBannerText.ForeColor = WeatherPalette.ErrorInk;
            lblBannerText.Text = message;
            prgLoading.Visible = false;
            btnDismissBanner.Visible = true;
            pnlBanner.Visible = true;
        }

        private void HideBanner()
        {
            prgLoading.Visible = false;
            pnlBanner.Visible = false;
        }

        private void DisplayWeather(WeatherData weather)
        {
            lblCity.Text = $"{weather.City}, {weather.Country}";
            lblTimestamp.Text = FormatObservedTimestamp(weather);
            lblTemperature.Text = WeatherService.FormatTemperature(weather.TemperatureCelsius, _unit);

            string feelsLike = WeatherService.FormatTemperature(weather.FeelsLikeCelsius, _unit);
            string high = weather.TempMaxCelsius is null ? "—" : WeatherService.FormatTemperature(weather.TempMaxCelsius.Value, _unit, "0");
            string low = weather.TempMinCelsius is null ? "—" : WeatherService.FormatTemperature(weather.TempMinCelsius.Value, _unit, "0");
            lblFeelsRange.Text = $"Feels like {feelsLike}  ·  High {high}  ·  Low {low}";

            pillCondition.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(weather.Description);
            pillCondition.Visible = !string.IsNullOrWhiteSpace(weather.Description);

            glyphWeather.Condition = string.IsNullOrWhiteSpace(weather.ConditionMain)
                ? weather.Description
                : weather.ConditionMain;

            lblHumidityValue.Text = $"{weather.HumidityPercent}%";
            lblHumiditySub.Text = weather.HumidityPercent switch
            {
                < 35 => "Dry air",
                <= 65 => "Comfortable",
                _ => "Humid"
            };

            lblWindValue.Text = WeatherService.FormatWindSpeed(weather.WindSpeedMps, _unit);
            lblWindSub.Text = _unit == TemperatureUnit.Fahrenheit ? "Miles per hour" : "Kilometers per hour";

            lblPressureValue.Text = $"{weather.PressureHpa:N0} hPa";
            lblPressureSub.Text = weather.PressureHpa switch
            {
                < 1005 => "Low pressure",
                <= 1022 => "Normal pressure",
                _ => "High pressure"
            };

            lblVisibilityValue.Text = WeatherService.FormatVisibility(weather.VisibilityMeters, _unit);
            lblVisibilitySub.Text = weather.CloudinessPercent is null
                ? "Cloud cover: —"
                : $"Cloud cover: {weather.CloudinessPercent}%";
        }

        private static string FormatObservedTimestamp(WeatherData weather)
        {
            if (weather.ObservedAtUtc is null)
            {
                return "Latest observation";
            }

            if (weather.TimezoneOffsetSeconds is int offsetSeconds)
            {
                try
                {
                    DateTimeOffset local = weather.ObservedAtUtc.Value.ToOffset(TimeSpan.FromSeconds(offsetSeconds));
                    return $"Observed {local:ddd, MMM d · HH:mm} local time";
                }
                catch (ArgumentOutOfRangeException)
                {
                    // Fall through to UTC timestamp.
                }
            }

            return $"Observed {weather.ObservedAtUtc.Value:ddd, MMM d · HH:mm} UTC";
        }
    }
}
