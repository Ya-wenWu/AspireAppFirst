using Avalonia.Controls;
using Avalonia.Input;
using AspireAppFirst.TaskbarCafe.Platform;

namespace AspireAppFirst.TaskbarCafe;

public partial class MainWindow : Window
{
    private TaskbarDocker? _docker;

    public MainWindow()
    {
        InitializeComponent();
        Opened += (_, _) => _docker = new TaskbarDocker(this);
        Closed += (_, _) => _docker?.Dispose();

        // 右鍵關閉(視窗沒有標題列,需要一個離開的方式)
        PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
                Close();
        };
    }
}
