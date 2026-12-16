using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace MusicShop.Converters
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var fileName = value as string;

            if(string.IsNullOrWhiteSpace(fileName))
                return null;

            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Images", fileName);

            return File.Exists(path) ? new Uri(path) : null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
