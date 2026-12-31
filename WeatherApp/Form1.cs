namespace WeatherApp
{
    public partial class MainForm : Form
    {
        private readonly WeatherService _weatherService = new();

        public MainForm()
        {
            InitializeComponent();

            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.Items.AddRange(WeatherService.SupportedLanguages);
            cboLanguage.SelectedIndex = 0;
        }

        private async void btnGetWeather_Click(object sender, EventArgs e)
        {
            string city = txtCity.Text.Trim();
            string language = cboLanguage.SelectedItem?.ToString() ?? "en";

            if (string.IsNullOrEmpty(city))
            {
                MessageBox.Show("Please enter a city name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGetWeather.Enabled = false;
            try
            {
                string apiKey = WeatherService.GetApiKey();
                WeatherData weather = await _weatherService.FetchWeatherAsync(city, language, apiKey);
                DisplayWeather(weather);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGetWeather.Enabled = true;
            }
        }

        private void DisplayWeather(WeatherData weather)
        {
            lblCity.Text = $"City: {weather.City}";
            lblTemperature.Text = $"Temperature: {weather.TemperatureCelsius:0.#} °C";
            lblDescription.Text = $"Description: {weather.Description}";
            lblHumidity.Text = $"Humidity: {weather.HumidityPercent}%";
            lblPressure.Text = $"Pressure: {weather.PressureHpa} hPa";
            lblCountry.Text = $"Country: {weather.Country}";
        }
    }
}