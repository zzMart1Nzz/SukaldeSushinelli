using SushinelliSukaldea.Services;
using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace SushinelliSukaldea.Converters
{
    public sealed class UrlToBitmapImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var url = value as string;
            if (string.IsNullOrWhiteSpace(url))
                return null;

            Uri abs;
            if (Uri.TryCreate(url, UriKind.Absolute, out abs))
                return Load(abs);

            Uri combined;
            if (Uri.TryCreate(new Uri(ApiEndpoints.BaseUrl), url.TrimStart('/'), out combined))
                return Load(combined);

            return null;
        }

        private static BitmapImage Load(Uri uri)
        {
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = uri;
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                return bmp;
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
