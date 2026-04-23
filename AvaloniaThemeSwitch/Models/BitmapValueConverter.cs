using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaThemeSwitch.Models
{
    internal class BitmapValueConverter : IValueConverter
    {

        private readonly HttpClient httpClient = new();
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is string url && !string.IsNullOrWhiteSpace(url))
            {
                try
                {
                    var response = httpClient.GetAsync(url).Result;
                    response.EnsureSuccessStatusCode();
                    var steam = response.Content.ReadAsStream();
                    return new Bitmap(steam);
                }
                catch(HttpRequestException ex)
                {
                    Console.WriteLine("???");
                    return null;
                }
            }
            throw new NotSupportedException();
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
