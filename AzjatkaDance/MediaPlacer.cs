using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace AzjatkaDance
{
    public class MediaPlacer
    {
        private GifWindow? _gifWindow;

        public MediaPlacer(GifWindow? gifWindow)
        {
            _gifWindow = gifWindow;
        }

        public void PlaceAnimatedMedia(string mediaPath)
        {
            var media = new MediaElement();
            media.Source = new Uri(mediaPath, UriKind.Absolute);
            media.LoadedBehavior = MediaState.Play;
            media.UnloadedBehavior = MediaState.Manual;
            media.Stretch = System.Windows.Media.Stretch.Fill;

            media.MediaEnded += (s, e) =>
            {
                media.Position = TimeSpan.Zero;
                media.Play();
            };

            media.MediaOpened += (s, e) =>
            {
                _gifWindow.Width = media.NaturalVideoWidth;
                _gifWindow.Height = media.NaturalVideoHeight;
                _gifWindow.Left = 0;
                _gifWindow.Top = SystemParameters.PrimaryScreenHeight - _gifWindow.Height;

                // Notify that size is now set
                _gifWindow.NotifySizeInitialized();
            };

            _gifWindow.Content = media;
            _gifWindow.Show();
        }

        public void PlaceStaticMedia(string mediaPath)
        {
            var img = new Image();
            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.UriSource = new Uri(mediaPath, UriKind.Absolute);
            bitmapImage.EndInit();

            img.Source = bitmapImage;
            img.Stretch = System.Windows.Media.Stretch.Fill;

            _gifWindow.Width = bitmapImage.PixelWidth;
            _gifWindow.Height = bitmapImage.PixelHeight;
            _gifWindow.Left = 0;
            _gifWindow.Top = SystemParameters.PrimaryScreenHeight - _gifWindow.Height;

            _gifWindow.Content = img;
            _gifWindow.Show();

            // Notify that size is now set
            _gifWindow.NotifySizeInitialized();
        }
    }
}