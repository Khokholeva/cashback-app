namespace cashback_maui.Views.Controls;

public partial class ColorPalette : ContentView
{
    private float _hue;
    private float _saturation = 1;
    private float _brightness = 1;

    private readonly PaletteDrawable _paletteDrawable;
    private readonly HueDrawable _hueDrawable;

    public event EventHandler<Color>? ColorChanged;

    public ColorPalette()
    {
        InitializeComponent();

        _paletteDrawable = new PaletteDrawable(this);
        _hueDrawable = new HueDrawable(this);

        ColorArea.Drawable = _paletteDrawable;
        HueArea.Drawable = _hueDrawable;

        UpdateDrawings();
    }

    // Установка цвета из HEX
    public void SetColor(string hex)
    {
        try
        {
            Color color = Color.FromArgb(hex);

            RgbToHsv(
                color.Red,
                color.Green,
                color.Blue,
                out _hue,
                out _saturation,
                out _brightness);

            UpdateDrawings();
        }
        catch
        {
            // Некорректный HEX игнорируется.
        }
    }

    // Преобразование RGB в HSV
    private static void RgbToHsv(
        float r,
        float g,
        float b,
        out float hue,
        out float saturation,
        out float brightness)
    {
        float max = Math.Max(r, Math.Max(g, b));
        float min = Math.Min(r, Math.Min(g, b));
        float delta = max - min;

        brightness = max;
        saturation = max == 0 ? 0 : delta / max;

        if (delta == 0)
        {
            hue = 0;
        }
        else if (max == r)
        {
            hue = 60 * (((g - b) / delta) % 6);
        }
        else if (max == g)
        {
            hue = 60 * (((b - r) / delta) + 2);
        }
        else
        {
            hue = 60 * (((r - g) / delta) + 4);
        }

        if (hue < 0)
            hue += 360;
    }

    private static Color HsvToColor(float hue, float saturation, float brightness)
    {
        hue = (hue % 360 + 360) % 360;

        float c = brightness * saturation;
        float x = c * (1 - Math.Abs((hue / 60) % 2 - 1));
        float m = brightness - c;

        float r, g, b;

        if (hue < 60)
            (r, g, b) = (c, x, 0);
        else if (hue < 120)
            (r, g, b) = (x, c, 0);
        else if (hue < 180)
            (r, g, b) = (0, c, x);
        else if (hue < 240)
            (r, g, b) = (0, x, c);
        else if (hue < 300)
            (r, g, b) = (x, 0, c);
        else
            (r, g, b) = (c, 0, x);

        return new Color(r + m, g + m, b + m);
    }

    // Выбор цвета в прямоугольнике
    private void OnAreaInteraction(
        object? sender,
        TouchEventArgs e)
    {
        if (e.Touches.Length == 0)
            return;

        Point touch = e.Touches[0];

        float width = (float)ColorArea.Width;
        float height = (float)ColorArea.Height;

        if (width <= 0 || height <= 0)
            return;

        _saturation = Math.Clamp(
            (float)touch.X / width, 0, 1);

        _brightness = 1 - Math.Clamp(
            (float)touch.Y / height, 0, 1);

        NotifyColorChanged();
    }

    // Выбор оттенка на ползунке
    private void OnHueInteraction(
        object? sender,
        TouchEventArgs e)
    {
        if (e.Touches.Length == 0)
            return;

        float width = (float)HueArea.Width;

        if (width <= 0)
            return;

        _hue = Math.Clamp(
            (float)e.Touches[0].X / width, 0, 1) * 360;

        NotifyColorChanged();
    }

    // Обновление цвета и передача его в Popup
    private void NotifyColorChanged()
    {
        UpdateDrawings();

        Color color = HsvToColor(
            _hue,
            _saturation,
            _brightness);

        ColorChanged?.Invoke(this, color);
    }

    private void UpdateDrawings()
    {
        ColorArea.Invalidate();
        HueArea.Invalidate();
    }

    // Рисование прямоугольника насыщенности и яркости
    private class PaletteDrawable : IDrawable
    {
        private readonly ColorPalette _owner;

        public PaletteDrawable(ColorPalette owner)
        {
            _owner = owner;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float width = dirtyRect.Width;
            float height = dirtyRect.Height;

            if (width <= 0 || height <= 0)
                return;

            RectF rect = new(0, 0, width, height);

            Color hueColor = HsvToColor(
                _owner._hue, 1, 1);

            // Белый -> выбранный оттенок
            var horizontalGradient = new LinearGradientPaint
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 0),

                GradientStops = new[]
                {
                    new PaintGradientStop(0, Colors.White),
                    new PaintGradientStop(1, hueColor)
                }
            };

            canvas.SetFillPaint(horizontalGradient, rect);
            canvas.FillRectangle(rect);

            // Прозрачный -> чёрный
            var verticalGradient = new LinearGradientPaint
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(0, 1),

                GradientStops = new[]
                {
                    new PaintGradientStop(
                        0, Color.FromRgba(0, 0, 0, 0)),

                    new PaintGradientStop(1, Colors.Black)
                }
            };

            canvas.SetFillPaint(verticalGradient, rect);
            canvas.FillRectangle(rect);

            // Индикатор выбранной позиции
            float x = _owner._saturation * width;
            float y = (1 - _owner._brightness) * height;

            canvas.StrokeColor = Colors.White;
            canvas.StrokeSize = 3;
            canvas.DrawCircle(x, y, 7);

            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 1;
            canvas.DrawCircle(x, y, 8);
        }
    }

    // Рисование радужного ползунка оттенка
    private class HueDrawable : IDrawable
    {
        private readonly ColorPalette _owner;

        public HueDrawable(ColorPalette owner)
        {
            _owner = owner;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float width = dirtyRect.Width;
            float height = dirtyRect.Height;

            if (width <= 0 || height <= 0)
                return;

            RectF rect = new(0, 0, width, height);

            var gradient = new LinearGradientPaint
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 0),

                GradientStops = new[]
                {
                    new PaintGradientStop(0, HsvToColor(0, 1, 1)),
                    new PaintGradientStop(1f / 6, HsvToColor(60, 1, 1)),
                    new PaintGradientStop(2f / 6, HsvToColor(120, 1, 1)),
                    new PaintGradientStop(3f / 6, HsvToColor(180, 1, 1)),
                    new PaintGradientStop(4f / 6, HsvToColor(240, 1, 1)),
                    new PaintGradientStop(5f / 6, HsvToColor(300, 1, 1)),
                    new PaintGradientStop(1, HsvToColor(360, 1, 1))
                }
            };

            canvas.SetFillPaint(gradient, rect);
            canvas.FillRectangle(rect);

            // Индикатор выбранного оттенка
            float x = _owner._hue / 360 * width;

            canvas.StrokeColor = Colors.White;
            canvas.StrokeSize = 3;
            canvas.DrawLine(x, 0, x, height);

            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 1;
            canvas.DrawLine(x - 1.5f, 0, x - 1.5f, height);
            canvas.DrawLine(x + 1.5f, 0, x + 1.5f, height);
        }
    }
}
