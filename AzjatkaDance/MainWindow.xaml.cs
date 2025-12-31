using Microsoft.Win32;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AzjatkaDance;

public partial class MainWindow : Window
{
    private GifWindow? _gifWindow;
    private bool _isUpdatingSliders = false;

    public MainWindow()
    {
        InitializeComponent();
        SetBitmapBackground("ortis.gif");
    }

    private void SetBitmapBackground(string file)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.UriSource = new Uri(file, UriKind.RelativeOrAbsolute);
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.EndInit();

        var image = new Image
        {
            Source = bitmap,
            Stretch = Stretch.UniformToFill
        };

        BackgroundContainer.Children.Clear();
        BackgroundContainer.Children.Add(image);
    }

    ~MainWindow()
    {
        if (_gifWindow != null && _gifWindow.IsVisible)
        {
            _gifWindow.SizeInitialized -= GifWindow_SizeInitialized;
            _gifWindow.Close();
        }
    }

    private void BackgroundGif_MediaEnded(object sender, RoutedEventArgs e)
    {
        if (sender is MediaElement media)
        {
            media.Position = TimeSpan.Zero;
            media.Play();
        }
    }

    private void BtnSecret_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Get the directory where the EXE is located
            string? exeDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            if (exeDirectory == null)
            {
                MessageBox.Show("Could not find application directory.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Look for secret.jpg, secret.png, secret.gif, or secret.mp4
            string[] possibleFiles = { "secret.jpg", "secret.png", "secret.gif", "secret.mp4" };
            string? secretFile = null;

            foreach (var file in possibleFiles)
            {
                string fullPath = Path.Combine(exeDirectory, file);
                if (File.Exists(fullPath))
                {
                    secretFile = fullPath;
                    break;
                }
            }

            if (secretFile == null)
            {
                MessageBox.Show("No secret background found!\nPlace 'secret.jpg', 'secret.png', 'secret.gif', or 'secret.mp4' in the application folder.",
                    "Secret Background", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Clear existing background
            BackgroundContainer.Children.Clear();

            // Check if it's a video/gif or static image
            string ext = Path.GetExtension(secretFile).ToLower();

            if (ext == ".mp4" || ext == ".gif")
            {
                // Use MediaElement for videos and animated GIFs
                var media = new MediaElement();
                media.Source = new Uri(secretFile, UriKind.Absolute);
                media.LoadedBehavior = MediaState.Play;
                media.UnloadedBehavior = MediaState.Manual;
                media.Stretch = System.Windows.Media.Stretch.UniformToFill;
                media.MediaEnded += (s, ev) =>
                {
                    media.Position = TimeSpan.Zero;
                    media.Play();
                };

                BackgroundContainer.Children.Add(media);
            }
            else
            {
                // Use Image for static images
                var img = new Image();
                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.UriSource = new Uri(secretFile, UriKind.Absolute);
                bitmapImage.EndInit();

                img.Source = bitmapImage;
                img.Stretch = System.Windows.Media.Stretch.UniformToFill;

                BackgroundContainer.Children.Add(img);
            }

            MessageBox.Show("Secret background loaded! 🎉", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading secret background: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnCustom_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Title = "Select a media file";
        openFileDialog.Filter = "Media files (*.mp4;*.gif;*.png;*.jpg;*.jpeg;*.bmp)|*.mp4;*.gif;*.png;*.jpg;*.jpeg;*.bmp|Video files (*.mp4)|*.mp4|GIF files (*.gif)|*.gif|Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All files (*.*)|*.*";

        if (openFileDialog.ShowDialog() == true)
        {
            if (_gifWindow != null && _gifWindow.IsVisible)
            {
                _gifWindow.SizeInitialized -= GifWindow_SizeInitialized;
                _gifWindow.Close();
            }

            _gifWindow = new GifWindow(openFileDialog.FileName);
            _gifWindow.SizeInitialized += GifWindow_SizeInitialized;
            _gifWindow.ShowMedia();
        }
    }

    private void BtnFlopka_Click(object sender, RoutedEventArgs e)
    {
        if (_gifWindow != null && _gifWindow.IsVisible)
        {
            _gifWindow.SizeInitialized -= GifWindow_SizeInitialized;
            _gifWindow.Close();
        }

        _gifWindow = new GifWindow("flopka.mp4");
        _gifWindow.SizeInitialized += GifWindow_SizeInitialized;
        _gifWindow.ShowMedia();
    }

    private void BtnAzjatka_Click(object sender, RoutedEventArgs e)
    {
        if (_gifWindow != null && _gifWindow.IsVisible)
        {
            _gifWindow.SizeInitialized -= GifWindow_SizeInitialized;
            _gifWindow.Close();
        }

        _gifWindow = new GifWindow("azjatka.mp4");
        _gifWindow.SizeInitialized += GifWindow_SizeInitialized;
        _gifWindow.ShowMedia();
    }

    private void GifWindow_SizeInitialized(object? sender, EventArgs e)
    {
        if (_gifWindow != null)
        {
            _isUpdatingSliders = true;

            if (_gifWindow.Width > WidthSlider.Maximum)
                WidthSlider.Maximum = _gifWindow.Width + 500;
            if (_gifWindow.Height > HeightSlider.Maximum)
                HeightSlider.Maximum = _gifWindow.Height + 500;

            WidthSlider.Value = _gifWindow.Width;
            HeightSlider.Value = _gifWindow.Height;

            _isUpdatingSliders = false;
        }
    }

    private void SizeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_isUpdatingSliders) return;

        if (_gifWindow != null && _gifWindow.IsVisible)
        {
            _gifWindow.UpdateSize((int)WidthSlider.Value, (int)HeightSlider.Value);
        }
    }

    private void BtnExit_Click(object sender, RoutedEventArgs e)
    {
        _gifWindow?.Close();
    }
}