using Avalonia;
using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaThemeSwitch.Models
{
    public class TopCornerConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CornerRadius cornerRadius)
            {
                // 只保留顶部两个角的圆角值
                return new CornerRadius(
                    cornerRadius.TopLeft,     // 左上角
                    cornerRadius.TopRight,    // 右上角
                    0,                        // 右下角（设为0）
                    0                         // 左下角（设为0）
                );
            }
            return new CornerRadius(0);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
