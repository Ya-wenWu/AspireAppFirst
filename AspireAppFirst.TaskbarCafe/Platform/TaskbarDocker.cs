using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.Shell;
using Windows.Win32.UI.WindowsAndMessaging;

namespace AspireAppFirst.TaskbarCafe.Platform;

/// <summary>
/// 把 Avalonia 視窗貼在 Windows 工作列正上方,並在全螢幕應用程式執行時隱藏。
/// Avalonia 負責畫面,Win32 細節(工作列位置、全螢幕偵測、視窗樣式)交給 CsWin32。
/// </summary>
internal sealed class TaskbarDocker : IDisposable
{
    private static readonly HWND TopMost = new(-1);

    private readonly Window _window;
    private readonly HWND _hwnd;
    private readonly DispatcherTimer _timer;
    private PixelPoint _lastPosition = new(int.MinValue, int.MinValue);

    public TaskbarDocker(Window window)
    {
        _window = window;
        _hwnd = new HWND(window.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero);

        ApplyExtendedStyles();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _timer.Tick += (_, _) => Tick();
        _timer.Start();
        Tick();
    }

    /// <summary>不進 Alt+Tab、點擊時不搶焦點。</summary>
    private void ApplyExtendedStyles()
    {
        if (_hwnd.IsNull) return;

        var style = PInvoke.GetWindowLong(_hwnd, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE);
        style |= (nint)(uint)(WINDOW_EX_STYLE.WS_EX_TOOLWINDOW | WINDOW_EX_STYLE.WS_EX_NOACTIVATE);
        PInvoke.SetWindowLong(_hwnd, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE, (int)style);
    }

    private void Tick()
    {
        if (IsFullScreenAppRunning())
        {
            if (_window.IsVisible) _window.Hide();
            return;
        }

        if (!_window.IsVisible) _window.Show();

        Reposition();
        KeepOnTop();
    }

    private void Reposition()
    {
        var taskbar = PInvoke.FindWindow("Shell_TrayWnd", null);
        if (taskbar.IsNull || !PInvoke.GetWindowRect(taskbar, out var rect)) return;

        var scale = _window.RenderScaling;
        var width = (int)Math.Round(_window.Width * scale);
        var height = (int)Math.Round(_window.Height * scale);

        // 水平置中於螢幕,垂直貼在工作列上緣
        var centerX = (rect.left + rect.right) / 2;
        var target = new PixelPoint(centerX - width / 2, rect.top - height);

        // 位置沒變就不要動,避免重繪造成閃爍
        if (target == _lastPosition) return;
        _lastPosition = target;
        _window.Position = target;
    }

    /// <summary>用 NOACTIVATE 重新宣告 TOPMOST,不改位置大小也不搶焦點。</summary>
    private void KeepOnTop()
    {
        if (_hwnd.IsNull) return;

        PInvoke.SetWindowPos(
            _hwnd, TopMost, 0, 0, 0, 0,
            SET_WINDOW_POS_FLAGS.SWP_NOMOVE |
            SET_WINDOW_POS_FLAGS.SWP_NOSIZE |
            SET_WINDOW_POS_FLAGS.SWP_NOACTIVATE);
    }

    private static bool IsFullScreenAppRunning()
    {
        if (PInvoke.SHQueryUserNotificationState(out var state).Failed) return false;

        return state is QUERY_USER_NOTIFICATION_STATE.QUNS_BUSY
            or QUERY_USER_NOTIFICATION_STATE.QUNS_RUNNING_D3D_FULL_SCREEN
            or QUERY_USER_NOTIFICATION_STATE.QUNS_PRESENTATION_MODE;
    }

    public void Dispose() => _timer.Stop();
}
