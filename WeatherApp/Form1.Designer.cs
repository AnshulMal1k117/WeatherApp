namespace WeatherApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _searchCts?.Cancel();
                _searchCts?.Dispose();
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            rootLayout = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlSearchCard = new RoundedCardPanel();
            searchLayout = new TableLayoutPanel();
            pnlCityBox = new RoundedCardPanel();
            txtCity = new TextBox();
            cboLanguage = new ComboBox();
            pnlUnitToggle = new TableLayoutPanel();
            btnUnitC = new Button();
            btnUnitF = new Button();
            btnGetWeather = new Button();
            pnlBanner = new RoundedCardPanel();
            bannerLayout = new TableLayoutPanel();
            lblBannerText = new Label();
            prgLoading = new ProgressBar();
            btnDismissBanner = new Button();
            pnlHeroCard = new RoundedCardPanel();
            heroLayout = new TableLayoutPanel();
            pnlHeroLeft = new FlowLayoutPanel();
            lblCity = new Label();
            lblTimestamp = new Label();
            lblTemperature = new Label();
            lblFeelsRange = new Label();
            pillCondition = new PillLabel();
            glyphWeather = new WeatherGlyphControl();
            metricsGrid = new TableLayoutPanel();
            pnlHumidity = new RoundedCardPanel();
            icoHumidity = new MetricIconControl();
            lblHumidityCaption = new Label();
            lblHumidityValue = new Label();
            lblHumiditySub = new Label();
            pnlWind = new RoundedCardPanel();
            icoWind = new MetricIconControl();
            lblWindCaption = new Label();
            lblWindValue = new Label();
            lblWindSub = new Label();
            pnlPressure = new RoundedCardPanel();
            icoPressure = new MetricIconControl();
            lblPressureCaption = new Label();
            lblPressureValue = new Label();
            lblPressureSub = new Label();
            pnlVisibility = new RoundedCardPanel();
            icoVisibility = new MetricIconControl();
            lblVisibilityCaption = new Label();
            lblVisibilityValue = new Label();
            lblVisibilitySub = new Label();

            SuspendLayout();

            // rootLayout
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowCount = 5;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            rootLayout.Padding = new Padding(24, 18, 24, 22);
            rootLayout.BackColor = WeatherPalette.WindowBg;

            // Header
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.AutoSize = true;
            pnlHeader.Margin = new Padding(0, 0, 0, 12);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = WeatherPalette.InkPrimary;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Weather";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = WeatherPalette.InkSecondary;
            lblSubtitle.Location = new Point(2, 34);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Current conditions and atmospheric metrics";

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            // Search Card
            pnlSearchCard.Dock = DockStyle.Fill;
            pnlSearchCard.Height = 64;
            pnlSearchCard.Margin = new Padding(0, 0, 0, 12);
            pnlSearchCard.Padding = new Padding(12, 11, 12, 11);

            searchLayout.Dock = DockStyle.Fill;
            searchLayout.ColumnCount = 4;
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
            searchLayout.RowCount = 1;
            searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlCityBox.Dock = DockStyle.Fill;
            pnlCityBox.CornerRadius = 8;
            pnlCityBox.CardColor = WeatherPalette.WindowBg;
            pnlCityBox.BorderColor = WeatherPalette.BorderStrong;
            pnlCityBox.Margin = new Padding(0, 0, 8, 0);
            pnlCityBox.Padding = new Padding(10, 9, 10, 7);

            txtCity.BorderStyle = BorderStyle.None;
            txtCity.BackColor = WeatherPalette.WindowBg;
            txtCity.ForeColor = WeatherPalette.InkPrimary;
            txtCity.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtCity.Dock = DockStyle.Fill;
            txtCity.Name = "txtCity";
            txtCity.PlaceholderText = "Search city (e.g., Seattle, Tokyo, London)";
            txtCity.TabIndex = 0;
            txtCity.AccessibleName = "City name";
            pnlCityBox.Controls.Add(txtCity);

            cboLanguage.Dock = DockStyle.Fill;
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cboLanguage.Margin = new Padding(0, 6, 8, 4);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.TabIndex = 1;
            cboLanguage.AccessibleName = "Response language";

            pnlUnitToggle.Dock = DockStyle.Fill;
            pnlUnitToggle.ColumnCount = 2;
            pnlUnitToggle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlUnitToggle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlUnitToggle.RowCount = 1;
            pnlUnitToggle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlUnitToggle.Margin = new Padding(0, 1, 8, 1);

            btnUnitC.Dock = DockStyle.Fill;
            btnUnitC.FlatStyle = FlatStyle.Flat;
            btnUnitC.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnUnitC.Margin = new Padding(0, 0, 1, 0);
            btnUnitC.Name = "btnUnitC";
            btnUnitC.TabIndex = 2;
            btnUnitC.Text = "°C";
            btnUnitC.Cursor = Cursors.Hand;
            btnUnitC.AccessibleName = "Display temperature in Celsius";
            btnUnitC.Click += btnUnitC_Click;

            btnUnitF.Dock = DockStyle.Fill;
            btnUnitF.FlatStyle = FlatStyle.Flat;
            btnUnitF.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnUnitF.Margin = new Padding(1, 0, 0, 0);
            btnUnitF.Name = "btnUnitF";
            btnUnitF.TabIndex = 3;
            btnUnitF.Text = "°F";
            btnUnitF.Cursor = Cursors.Hand;
            btnUnitF.AccessibleName = "Display temperature in Fahrenheit";
            btnUnitF.Click += btnUnitF_Click;

            pnlUnitToggle.Controls.Add(btnUnitC, 0, 0);
            pnlUnitToggle.Controls.Add(btnUnitF, 1, 0);

            btnGetWeather.Dock = DockStyle.Fill;
            btnGetWeather.FlatStyle = FlatStyle.Flat;
            btnGetWeather.FlatAppearance.BorderSize = 0;
            btnGetWeather.FlatAppearance.MouseOverBackColor = WeatherPalette.AccentHover;
            btnGetWeather.FlatAppearance.MouseDownBackColor = WeatherPalette.AccentPressed;
            btnGetWeather.BackColor = WeatherPalette.Accent;
            btnGetWeather.ForeColor = Color.White;
            btnGetWeather.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnGetWeather.Margin = new Padding(0, 1, 0, 1);
            btnGetWeather.Name = "btnGetWeather";
            btnGetWeather.TabIndex = 4;
            btnGetWeather.Text = "Search";
            btnGetWeather.Cursor = Cursors.Hand;
            btnGetWeather.Click += btnGetWeather_Click;

            searchLayout.Controls.Add(pnlCityBox, 0, 0);
            searchLayout.Controls.Add(cboLanguage, 1, 0);
            searchLayout.Controls.Add(pnlUnitToggle, 2, 0);
            searchLayout.Controls.Add(btnGetWeather, 3, 0);
            pnlSearchCard.Controls.Add(searchLayout);

            // Inline Status / Error / Loading Banner
            pnlBanner.Dock = DockStyle.Fill;
            pnlBanner.CornerRadius = 10;
            pnlBanner.CardColor = WeatherPalette.AccentSoft;
            pnlBanner.BorderColor = WeatherPalette.AccentBorder;
            pnlBanner.Height = 46;
            pnlBanner.Margin = new Padding(0, 0, 0, 12);
            pnlBanner.Padding = new Padding(14, 8, 10, 8);
            pnlBanner.Visible = false;

            bannerLayout.Dock = DockStyle.Fill;
            bannerLayout.ColumnCount = 3;
            bannerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bannerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bannerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bannerLayout.RowCount = 1;
            bannerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblBannerText.Dock = DockStyle.Fill;
            lblBannerText.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblBannerText.ForeColor = WeatherPalette.Accent;
            lblBannerText.TextAlign = ContentAlignment.MiddleLeft;
            lblBannerText.Name = "lblBannerText";

            prgLoading.Style = ProgressBarStyle.Marquee;
            prgLoading.MarqueeAnimationSpeed = 24;
            prgLoading.Size = new Size(120, 12);
            prgLoading.Anchor = AnchorStyles.Right;
            prgLoading.Margin = new Padding(8, 8, 8, 8);
            prgLoading.Visible = false;
            prgLoading.Name = "prgLoading";

            btnDismissBanner.FlatStyle = FlatStyle.Flat;
            btnDismissBanner.FlatAppearance.BorderSize = 0;
            btnDismissBanner.BackColor = Color.Transparent;
            btnDismissBanner.ForeColor = WeatherPalette.InkSecondary;
            btnDismissBanner.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnDismissBanner.Size = new Size(28, 28);
            btnDismissBanner.Anchor = AnchorStyles.Right;
            btnDismissBanner.Text = "×";
            btnDismissBanner.Cursor = Cursors.Hand;
            btnDismissBanner.AccessibleName = "Dismiss message";
            btnDismissBanner.Click += btnDismissBanner_Click;

            bannerLayout.Controls.Add(lblBannerText, 0, 0);
            bannerLayout.Controls.Add(prgLoading, 1, 0);
            bannerLayout.Controls.Add(btnDismissBanner, 2, 0);
            pnlBanner.Controls.Add(bannerLayout);

            // Hero Weather Card
            pnlHeroCard.Dock = DockStyle.Fill;
            pnlHeroCard.Margin = new Padding(0, 0, 0, 14);
            pnlHeroCard.Padding = new Padding(26, 20, 26, 20);

            heroLayout.Dock = DockStyle.Fill;
            heroLayout.ColumnCount = 2;
            heroLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            heroLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
            heroLayout.RowCount = 1;
            heroLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlHeroLeft.Dock = DockStyle.Fill;
            pnlHeroLeft.FlowDirection = FlowDirection.TopDown;
            pnlHeroLeft.WrapContents = false;
            pnlHeroLeft.AutoSize = false;
            pnlHeroLeft.Padding = new Padding(0, 4, 0, 0);

            lblCity.AutoSize = true;
            lblCity.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblCity.ForeColor = WeatherPalette.InkPrimary;
            lblCity.Margin = new Padding(0, 0, 0, 2);
            lblCity.Name = "lblCity";
            lblCity.Text = "Search for a city";

            lblTimestamp.AutoSize = true;
            lblTimestamp.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblTimestamp.ForeColor = WeatherPalette.InkMuted;
            lblTimestamp.Margin = new Padding(0, 0, 0, 10);
            lblTimestamp.Name = "lblTimestamp";
            lblTimestamp.Text = "Enter a city above to inspect live conditions.";

            lblTemperature.AutoSize = true;
            lblTemperature.Font = new Font("Segoe UI", 42F, FontStyle.Bold, GraphicsUnit.Point);
            lblTemperature.ForeColor = WeatherPalette.InkPrimary;
            lblTemperature.Margin = new Padding(-3, 0, 0, 4);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Text = "—";

            lblFeelsRange.AutoSize = true;
            lblFeelsRange.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblFeelsRange.ForeColor = WeatherPalette.InkSecondary;
            lblFeelsRange.Margin = new Padding(0, 0, 0, 10);
            lblFeelsRange.Name = "lblFeelsRange";
            lblFeelsRange.Text = "Feels like —  ·  High —  ·  Low —";

            pillCondition.Margin = new Padding(0, 2, 0, 0);
            pillCondition.Name = "pillCondition";
            pillCondition.Text = string.Empty;
            pillCondition.Visible = false;

            pnlHeroLeft.Controls.Add(lblCity);
            pnlHeroLeft.Controls.Add(lblTimestamp);
            pnlHeroLeft.Controls.Add(lblTemperature);
            pnlHeroLeft.Controls.Add(lblFeelsRange);
            pnlHeroLeft.Controls.Add(pillCondition);

            glyphWeather.Anchor = AnchorStyles.None;
            glyphWeather.Size = new Size(124, 124);
            glyphWeather.Name = "glyphWeather";

            heroLayout.Controls.Add(pnlHeroLeft, 0, 0);
            heroLayout.Controls.Add(glyphWeather, 1, 0);
            pnlHeroCard.Controls.Add(heroLayout);

            // 2x2 Metrics Grid
            metricsGrid.Dock = DockStyle.Fill;
            metricsGrid.ColumnCount = 2;
            metricsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            metricsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            metricsGrid.RowCount = 2;
            metricsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            metricsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            metricsGrid.Margin = new Padding(0);

            ConfigureMetricCard(pnlHumidity, icoHumidity, MetricIconKind.Humidity, lblHumidityCaption, "Humidity", lblHumidityValue, "—", lblHumiditySub, "Relative moisture", new Padding(0, 0, 7, 7));
            ConfigureMetricCard(pnlWind, icoWind, MetricIconKind.Wind, lblWindCaption, "Wind", lblWindValue, "—", lblWindSub, "Surface wind speed", new Padding(7, 0, 0, 7));
            ConfigureMetricCard(pnlPressure, icoPressure, MetricIconKind.Pressure, lblPressureCaption, "Pressure", lblPressureValue, "—", lblPressureSub, "Barometric level", new Padding(0, 7, 7, 0));
            ConfigureMetricCard(pnlVisibility, icoVisibility, MetricIconKind.Visibility, lblVisibilityCaption, "Visibility", lblVisibilityValue, "—", lblVisibilitySub, "Cloud cover: —", new Padding(7, 7, 0, 0));

            metricsGrid.Controls.Add(pnlHumidity, 0, 0);
            metricsGrid.Controls.Add(pnlWind, 1, 0);
            metricsGrid.Controls.Add(pnlPressure, 0, 1);
            metricsGrid.Controls.Add(pnlVisibility, 1, 1);

            rootLayout.Controls.Add(pnlHeader, 0, 0);
            rootLayout.Controls.Add(pnlSearchCard, 0, 1);
            rootLayout.Controls.Add(pnlBanner, 0, 2);
            rootLayout.Controls.Add(pnlHeroCard, 0, 3);
            rootLayout.Controls.Add(metricsGrid, 0, 4);

            // MainForm
            AcceptButton = btnGetWeather;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = WeatherPalette.WindowBg;
            ClientSize = new Size(760, 640);
            MinimumSize = new Size(680, 580);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            Controls.Add(rootLayout);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WeatherApp";
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigureMetricCard(
            RoundedCardPanel card,
            MetricIconControl icon,
            MetricIconKind kind,
            Label caption,
            string captionText,
            Label value,
            string valueText,
            Label sub,
            string subText,
            Padding margin)
        {
            card.Dock = DockStyle.Fill;
            card.Margin = margin;
            card.Padding = new Padding(18, 14, 18, 14);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            icon.Kind = kind;
            icon.Size = new Size(36, 36);
            icon.Margin = new Padding(0, 2, 10, 0);
            icon.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            caption.AutoSize = true;
            caption.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            caption.ForeColor = WeatherPalette.InkSecondary;
            caption.Text = captionText;
            caption.Margin = new Padding(0, 0, 0, 2);

            value.AutoSize = true;
            value.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            value.ForeColor = WeatherPalette.InkPrimary;
            value.Text = valueText;
            value.Anchor = AnchorStyles.Left;
            value.Margin = new Padding(0);

            sub.AutoSize = true;
            sub.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular, GraphicsUnit.Point);
            sub.ForeColor = WeatherPalette.InkMuted;
            sub.Text = subText;
            sub.Margin = new Padding(0, 2, 0, 0);

            layout.Controls.Add(icon, 0, 0);
            layout.SetRowSpan(icon, 2);
            layout.Controls.Add(caption, 1, 0);
            layout.Controls.Add(value, 1, 1);
            layout.Controls.Add(sub, 1, 2);
            card.Controls.Add(layout);
        }

        #endregion

        private TableLayoutPanel rootLayout = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private RoundedCardPanel pnlSearchCard = null!;
        private TableLayoutPanel searchLayout = null!;
        private RoundedCardPanel pnlCityBox = null!;
        private TextBox txtCity = null!;
        private ComboBox cboLanguage = null!;
        private TableLayoutPanel pnlUnitToggle = null!;
        private Button btnUnitC = null!;
        private Button btnUnitF = null!;
        private Button btnGetWeather = null!;
        private RoundedCardPanel pnlBanner = null!;
        private TableLayoutPanel bannerLayout = null!;
        private Label lblBannerText = null!;
        private ProgressBar prgLoading = null!;
        private Button btnDismissBanner = null!;
        private RoundedCardPanel pnlHeroCard = null!;
        private TableLayoutPanel heroLayout = null!;
        private FlowLayoutPanel pnlHeroLeft = null!;
        private Label lblCity = null!;
        private Label lblTimestamp = null!;
        private Label lblTemperature = null!;
        private Label lblFeelsRange = null!;
        private PillLabel pillCondition = null!;
        private WeatherGlyphControl glyphWeather = null!;
        private TableLayoutPanel metricsGrid = null!;
        private RoundedCardPanel pnlHumidity = null!;
        private MetricIconControl icoHumidity = null!;
        private Label lblHumidityCaption = null!;
        private Label lblHumidityValue = null!;
        private Label lblHumiditySub = null!;
        private RoundedCardPanel pnlWind = null!;
        private MetricIconControl icoWind = null!;
        private Label lblWindCaption = null!;
        private Label lblWindValue = null!;
        private Label lblWindSub = null!;
        private RoundedCardPanel pnlPressure = null!;
        private MetricIconControl icoPressure = null!;
        private Label lblPressureCaption = null!;
        private Label lblPressureValue = null!;
        private Label lblPressureSub = null!;
        private RoundedCardPanel pnlVisibility = null!;
        private MetricIconControl icoVisibility = null!;
        private Label lblVisibilityCaption = null!;
        private Label lblVisibilityValue = null!;
        private Label lblVisibilitySub = null!;
    }
}
