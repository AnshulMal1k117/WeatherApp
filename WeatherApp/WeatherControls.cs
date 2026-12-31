using System.Drawing.Drawing2D;

namespace WeatherApp
{
    internal static class WeatherPalette
    {
        public static readonly Color WindowBg = Color.FromArgb(243, 245, 248);
        public static readonly Color CardBg = Color.White;
        public static readonly Color SubtleBg = Color.FromArgb(238, 242, 247);
        public static readonly Color Border = Color.FromArgb(221, 227, 236);
        public static readonly Color BorderStrong = Color.FromArgb(196, 206, 220);

        public static readonly Color InkPrimary = Color.FromArgb(20, 28, 43);
        public static readonly Color InkSecondary = Color.FromArgb(80, 94, 117);
        public static readonly Color InkMuted = Color.FromArgb(107, 120, 142);

        public static readonly Color Accent = Color.FromArgb(29, 95, 214);
        public static readonly Color AccentHover = Color.FromArgb(22, 77, 178);
        public static readonly Color AccentPressed = Color.FromArgb(18, 64, 148);
        public static readonly Color AccentSoft = Color.FromArgb(234, 241, 252);
        public static readonly Color AccentBorder = Color.FromArgb(194, 215, 247);

        public static readonly Color ErrorBg = Color.FromArgb(253, 236, 236);
        public static readonly Color ErrorBorder = Color.FromArgb(242, 198, 198);
        public static readonly Color ErrorInk = Color.FromArgb(159, 31, 24);

        public static readonly Color SunWarm = Color.FromArgb(234, 152, 28);
        public static readonly Color CloudSlate = Color.FromArgb(124, 142, 168);
        public static readonly Color RainBlue = Color.FromArgb(42, 122, 216);
        public static readonly Color StormPurple = Color.FromArgb(99, 102, 168);
        public static readonly Color SnowIce = Color.FromArgb(88, 152, 204);
    }

    internal static class GraphicsExtensions
    {
        public static GraphicsPath CreateRoundedRectangle(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float diameter = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (diameter <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.Left, rect.Top, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Top, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.Left, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class RoundedCardPanel : Panel
    {
        private Color _cardColor = WeatherPalette.CardBg;
        private Color _borderColor = WeatherPalette.Border;
        private int _cornerRadius = 12;

        public RoundedCardPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
        }

        public Color CardColor
        {
            get => _cardColor;
            set { _cardColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float scale = DeviceDpi / 96f;
            float radius = _cornerRadius * scale;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

            using GraphicsPath path = GraphicsExtensions.CreateRoundedRectangle(rect, radius);
            using var fillBrush = new SolidBrush(_cardColor);
            using var borderPen = new Pen(_borderColor, 1f);
            e.Graphics.FillPath(fillBrush, path);
            e.Graphics.DrawPath(borderPen, path);

            base.OnPaint(e);
        }
    }

    public class PillLabel : Control
    {
        private Color _pillBackColor = WeatherPalette.AccentSoft;
        private Color _pillBorderColor = WeatherPalette.AccentBorder;

        public PillLabel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
            ForeColor = WeatherPalette.Accent;
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        }

        public Color PillBackColor
        {
            get => _pillBackColor;
            set { _pillBackColor = value; Invalidate(); }
        }

        public Color PillBorderColor
        {
            get => _pillBorderColor;
            set { _pillBorderColor = value; Invalidate(); }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            UpdateSizeToText();
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            UpdateSizeToText();
        }

        private void UpdateSizeToText()
        {
            if (string.IsNullOrEmpty(Text))
            {
                Size = Size.Empty;
                return;
            }

            float scale = DeviceDpi / 96f;
            Size measured = TextRenderer.MeasureText(Text, Font);
            int padX = (int)Math.Round(12 * scale);
            int padY = (int)Math.Round(5 * scale);
            Size = new Size(measured.Width + padX * 2, measured.Height + padY * 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (string.IsNullOrEmpty(Text))
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float radius = rect.Height / 2f;

            using GraphicsPath path = GraphicsExtensions.CreateRoundedRectangle(rect, radius);
            using var fillBrush = new SolidBrush(_pillBackColor);
            using var borderPen = new Pen(_pillBorderColor, 1f);
            e.Graphics.FillPath(fillBrush, path);
            e.Graphics.DrawPath(borderPen, path);

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    public class WeatherGlyphControl : Control
    {
        private string _condition = string.Empty;

        public WeatherGlyphControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
            Size = new Size(116, 116);
        }

        public string Condition
        {
            get => _condition;
            set { _condition = value ?? string.Empty; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float side = Math.Min(Width, Height);
            float cx = Width / 2f;
            float cy = Height / 2f;
            float s = side / 100f;

            // Subtle circular halo backing so the glyph reads as one balanced visual element.
            using (var bgBrush = new SolidBrush(WeatherPalette.SubtleBg))
            {
                g.FillEllipse(bgBrush, cx - 44 * s, cy - 44 * s, 88 * s, 88 * s);
            }

            string key = _condition.Trim().ToLowerInvariant();
            if (key is "clear")
            {
                DrawSun(g, cx, cy, 18 * s, s, WeatherPalette.SunWarm);
            }
            else if (key is "clouds")
            {
                DrawSun(g, cx - 10 * s, cy - 12 * s, 11 * s, s * 0.72f, WeatherPalette.SunWarm);
                DrawCloud(g, cx + 2 * s, cy + 5 * s, s * 0.95f, WeatherPalette.CloudSlate);
            }
            else if (key is "rain" or "drizzle")
            {
                DrawCloud(g, cx, cy - 6 * s, s * 0.92f, WeatherPalette.CloudSlate);
                DrawRainDrops(g, cx, cy + 16 * s, s, WeatherPalette.RainBlue);
            }
            else if (key is "thunderstorm")
            {
                DrawCloud(g, cx, cy - 7 * s, s * 0.92f, WeatherPalette.StormPurple);
                DrawLightning(g, cx, cy + 13 * s, s, WeatherPalette.SunWarm);
            }
            else if (key is "snow")
            {
                DrawCloud(g, cx, cy - 7 * s, s * 0.9f, WeatherPalette.CloudSlate);
                DrawSnowFlakes(g, cx, cy + 18 * s, s, WeatherPalette.SnowIce);
            }
            else if (key is "mist" or "fog" or "haze" or "smoke" or "dust")
            {
                DrawMist(g, cx, cy, s, WeatherPalette.CloudSlate);
            }
            else
            {
                DrawThermometerPlaceholder(g, cx, cy, s, WeatherPalette.InkMuted);
            }
        }

        private static void DrawSun(Graphics g, float cx, float cy, float r, float s, Color color)
        {
            using var brush = new SolidBrush(color);
            using var pen = new Pen(color, Math.Max(1.6f, 3.0f * s)) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            g.FillEllipse(brush, cx - r, cy - r, r * 2f, r * 2f);
            float inner = r + 5.5f * s;
            float outer = r + 12f * s;
            for (int i = 0; i < 8; i++)
            {
                double angle = i * Math.PI / 4.0;
                float cos = (float)Math.Cos(angle);
                float sin = (float)Math.Sin(angle);
                g.DrawLine(pen, cx + cos * inner, cy + sin * inner, cx + cos * outer, cy + sin * outer);
            }
        }

        private static void DrawCloud(Graphics g, float cx, float cy, float s, Color strokeColor)
        {
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(strokeColor, Math.Max(1.6f, 3.0f * s)) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };

            var path = new GraphicsPath();
            path.AddArc(cx - 24 * s, cy - 4 * s, 20 * s, 20 * s, 90, 180);
            path.AddArc(cx - 14 * s, cy - 18 * s, 26 * s, 26 * s, 185, 165);
            path.AddArc(cx + 6 * s, cy - 6 * s, 18 * s, 18 * s, 270, 180);
            path.CloseFigure();

            g.FillPath(fill, path);
            g.DrawPath(pen, path);
            path.Dispose();
        }

        private static void DrawRainDrops(Graphics g, float cx, float cy, float s, Color color)
        {
            using var pen = new Pen(color, Math.Max(1.8f, 2.8f * s)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            float[] offsets = { -13f, 0f, 13f };
            for (int i = 0; i < offsets.Length; i++)
            {
                float x = cx + offsets[i] * s;
                float yTop = cy + (i == 1 ? 3f : 0f) * s;
                g.DrawLine(pen, x, yTop, x - 3.5f * s, yTop + 10f * s);
            }
        }

        private static void DrawLightning(Graphics g, float cx, float cy, float s, Color color)
        {
            PointF[] bolt =
            {
                new(cx + 2 * s, cy - 2 * s),
                new(cx - 7 * s, cy + 10 * s),
                new(cx + 1 * s, cy + 10 * s),
                new(cx - 3 * s, cy + 22 * s),
                new(cx + 9 * s, cy + 7 * s),
                new(cx + 1 * s, cy + 7 * s)
            };
            using var brush = new SolidBrush(color);
            g.FillPolygon(brush, bolt);
        }

        private static void DrawSnowFlakes(Graphics g, float cx, float cy, float s, Color color)
        {
            using var brush = new SolidBrush(color);
            float d = 5.5f * s;
            g.FillEllipse(brush, cx - 14 * s - d / 2, cy - d / 2, d, d);
            g.FillEllipse(brush, cx - d / 2, cy + 4 * s - d / 2, d, d);
            g.FillEllipse(brush, cx + 14 * s - d / 2, cy - d / 2, d, d);
        }

        private static void DrawMist(Graphics g, float cx, float cy, float s, Color color)
        {
            using var pen = new Pen(color, Math.Max(2f, 3.2f * s)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(pen, cx - 22 * s, cy - 10 * s, cx + 18 * s, cy - 10 * s);
            g.DrawLine(pen, cx - 16 * s, cy, cx + 22 * s, cy);
            g.DrawLine(pen, cx - 20 * s, cy + 10 * s, cx + 14 * s, cy + 10 * s);
        }

        private static void DrawThermometerPlaceholder(Graphics g, float cx, float cy, float s, Color color)
        {
            using var pen = new Pen(color, Math.Max(1.6f, 2.8f * s)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            using var brush = new SolidBrush(WeatherPalette.Accent);

            g.DrawArc(pen, cx - 6 * s, cy - 22 * s, 12 * s, 12 * s, 180, 180);
            g.DrawLine(pen, cx - 6 * s, cy - 16 * s, cx - 6 * s, cy + 6 * s);
            g.DrawLine(pen, cx + 6 * s, cy - 16 * s, cx + 6 * s, cy + 6 * s);
            g.DrawArc(pen, cx - 12 * s, cy + 2 * s, 24 * s, 24 * s, -60, 300);

            g.FillEllipse(brush, cx - 6 * s, cy + 8 * s, 12 * s, 12 * s);
            using var mercury = new Pen(WeatherPalette.Accent, Math.Max(2f, 3.2f * s)) { StartCap = LineCap.Round };
            g.DrawLine(mercury, cx, cy - 6 * s, cx, cy + 12 * s);
        }
    }

    public enum MetricIconKind
    {
        Humidity,
        Wind,
        Pressure,
        Visibility
    }

    public class MetricIconControl : Control
    {
        public MetricIconKind Kind { get; set; }

        public MetricIconControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
            Size = new Size(34, 34);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float scale = DeviceDpi / 96f;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath bg = GraphicsExtensions.CreateRoundedRectangle(rect, 8 * scale))
            using (var fill = new SolidBrush(WeatherPalette.SubtleBg))
            {
                g.FillPath(fill, bg);
            }

            float cx = Width / 2f;
            float cy = Height / 2f;
            float s = Math.Min(Width, Height) / 34f;
            using var pen = new Pen(WeatherPalette.Accent, Math.Max(1.4f, 1.8f * s))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            switch (Kind)
            {
                case MetricIconKind.Humidity:
                    var drop = new GraphicsPath();
                    drop.AddLine(cx, cy - 8 * s, cx - 6 * s, cy + 1 * s);
                    drop.AddArc(cx - 6 * s, cy - 2 * s, 12 * s, 10 * s, 180, -180);
                    drop.CloseFigure();
                    g.DrawPath(pen, drop);
                    drop.Dispose();
                    break;
                case MetricIconKind.Wind:
                    g.DrawLine(pen, cx - 8 * s, cy - 3 * s, cx + 4 * s, cy - 3 * s);
                    g.DrawArc(pen, cx + 1.5f * s, cy - 8 * s, 5 * s, 5 * s, 90, -220);
                    g.DrawLine(pen, cx - 8 * s, cy + 2.5f * s, cx + 6 * s, cy + 2.5f * s);
                    g.DrawArc(pen, cx + 3.5f * s, cy + 2.5f * s, 5 * s, 5 * s, -90, 220);
                    break;
                case MetricIconKind.Pressure:
                    g.DrawArc(pen, cx - 8 * s, cy - 8 * s, 16 * s, 16 * s, 145, 250);
                    g.DrawLine(pen, cx, cy + 1 * s, cx + 4.5f * s, cy - 4 * s);
                    g.DrawEllipse(pen, cx - 1.5f * s, cy - 0.5f * s, 3 * s, 3 * s);
                    break;
                case MetricIconKind.Visibility:
                    var eye = new GraphicsPath();
                    eye.AddBezier(cx - 9 * s, cy, cx - 4 * s, cy - 7 * s, cx + 4 * s, cy - 7 * s, cx + 9 * s, cy);
                    eye.AddBezier(cx + 9 * s, cy, cx + 4 * s, cy + 7 * s, cx - 4 * s, cy + 7 * s, cx - 9 * s, cy);
                    g.DrawPath(pen, eye);
                    g.DrawEllipse(pen, cx - 2.6f * s, cy - 2.6f * s, 5.2f * s, 5.2f * s);
                    eye.Dispose();
                    break;
            }
        }
    }
}
