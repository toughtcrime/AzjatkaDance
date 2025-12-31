using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace AzjatkaDance;

public class GifWindow : Window
{
    private string _fileName;
    private IntPtr _hwnd = IntPtr.Zero;
    private DispatcherTimer _mouseCheckTimer;
    private bool _isMouseOver = false;

    public event EventHandler? SizeInitialized;

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int X;
        public int Y;
    }

    public GifWindow(string fileName)
    {
        _fileName = fileName;
        Loaded += Window_Loaded;
        SourceInitialized += Window_SourceInitialized!;

        _mouseCheckTimer = new DispatcherTimer();
        _mouseCheckTimer.Interval = TimeSpan.FromMilliseconds(100);
        _mouseCheckTimer.Tick += CheckMousePosition!;
    }

    private void Window_SourceInitialized(object sender, EventArgs e)
    {
        _hwnd = new WindowInteropHelper(this).Handle;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (_hwnd == IntPtr.Zero)
            _hwnd = new WindowInteropHelper(this).Handle;

        int extendedStyle = Extensions.GetWindowLong(_hwnd, Extensions.GWL_EXSTYLE);
        Extensions.SetWindowLong(_hwnd, Extensions.GWL_EXSTYLE, extendedStyle | Extensions.WS_EX_TRANSPARENT | Extensions.WS_EX_LAYERED);

        _mouseCheckTimer.Start();
    }

    private void CheckMousePosition(object sender, EventArgs e)
    {
        if (_hwnd == IntPtr.Zero) return;

        GetCursorPos(out POINT cursorPos);

        var windowRect = new System.Drawing.Rectangle((int)this.Left, (int)this.Top, (int)this.Width, (int)this.Height);
        bool isMouseOver = windowRect.Contains(cursorPos.X, cursorPos.Y);

        if (isMouseOver && !_isMouseOver)
        {
            _isMouseOver = true;
            this.Opacity = 0.5;
        }
        else if (!isMouseOver && _isMouseOver)
        {
            _isMouseOver = false;
            this.Opacity = 1.0;
        }
    }

    public void UpdateSize(int width, int height)
    {
        Width = width;
        Height = height;
        Top = SystemParameters.PrimaryScreenHeight - Height;
    }

    public void NotifySizeInitialized()
    {
        SizeInitialized?.Invoke(this, EventArgs.Empty);
    }

    public IntPtr GetHandle()
    {
        if (_hwnd == IntPtr.Zero)
            _hwnd = new WindowInteropHelper(this).Handle;
        return _hwnd;
    }

    public void ShowMedia()
    {
        Title = "Gif Display";
        WindowStyle = WindowStyle.None;
        Topmost = true;
        ShowInTaskbar = false;
        AllowsTransparency = true;
        Background = System.Windows.Media.Brushes.Transparent;
        Left = 0;
        Opacity = 1.0;

        string mediaPath;
        if (Path.IsPathRooted(_fileName))
        {
            mediaPath = _fileName;
        }
        else
        {
            string? exeDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            mediaPath = exeDirectory != null
                ? Path.Combine(exeDirectory, _fileName)
                : _fileName;
        }

        var mediaPlacer = new MediaPlacer(this);
        if (Extensions.IsVideoFile(mediaPath))
        {
            mediaPlacer.PlaceAnimatedMedia(mediaPath);
        }
        else
        {
            mediaPlacer.PlaceStaticMedia(mediaPath);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _mouseCheckTimer.Stop();
        base.OnClosed(e);
    }
}