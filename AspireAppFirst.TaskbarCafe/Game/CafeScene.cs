using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace AspireAppFirst.TaskbarCafe.Game;

/// <summary>
/// 用自訂繪製畫出咖啡館。目前是色塊佔位圖,
/// 之後可換成精靈圖(RenderOptions.BitmapInterpolationMode = None 以保留像素風)。
/// </summary>
public sealed class CafeScene : Control
{
    private readonly CafeState _state = new();
    private readonly DispatcherTimer _timer;
    private readonly Random _rng = new(7);
    private DateTime _last = DateTime.UtcNow;

    public CafeScene()
    {
        RenderOptions.SetBitmapInterpolationMode(this, Avalonia.Media.Imaging.BitmapInterpolationMode.None);

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        _timer.Tick += (_, _) =>
        {
            var now = DateTime.UtcNow;
            _state.Update((now - _last).TotalSeconds, Bounds.Width);
            _last = now;
            InvalidateVisual();
        };
        _timer.Start();
    }

    public override void Render(DrawingContext ctx)
    {
        var w = Bounds.Width;
        var h = Bounds.Height;

        // 店面
        ctx.DrawRectangle(new SolidColorBrush(Color.FromArgb(220, 60, 40, 30)), null,
            new Rect(180, h - 70, 200, 70), 6, 6);
        ctx.DrawRectangle(new SolidColorBrush(Color.FromRgb(200, 150, 90)), null,
            new Rect(180, h - 38, 200, 8));

        // 天氣粒子
        var weatherBrush = _state.Weather == "snow" ? Brushes.White : Brushes.LightSkyBlue;
        for (var i = 0; i < 25; i++)
        {
            var x = _rng.NextDouble() * w;
            var y = _rng.NextDouble() * h;
            ctx.DrawRectangle(weatherBrush, null,
                _state.Weather == "snow" ? new Rect(x, y, 2, 2) : new Rect(x, y, 1, 6));
        }

        // 客人
        foreach (var c in _state.Customers)
        {
            ctx.DrawRectangle(Brushes.Orange, null, new Rect(c.X, h - 30, 10, 22), 2, 2);
        }

        // 金幣
        var text = new FormattedText($"☕ {_state.Coins}", System.Globalization.CultureInfo.CurrentUICulture,
            FlowDirection.LeftToRight, Typeface.Default, 14, Brushes.White);
        ctx.DrawText(text, new Point(8, 6));
    }
}
