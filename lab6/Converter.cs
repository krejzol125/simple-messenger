using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace lab6
{
    [ValueConversion(typeof(DateTime), typeof(String))]
    public class Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "";
            DateTime time = (DateTime)value;
            TimeSpan timeSpan = DateTime.Now - time;
            if (timeSpan < TimeSpan.FromMinutes(1))
            {
                return "Now";
            }
            else if (timeSpan < TimeSpan.FromMinutes(15))
            {
                return $"{timeSpan.Minutes}m ago";
            }
            else if (timeSpan < TimeSpan.FromDays(1)) {
                return $"{time.Hour}:{time.Minute}";
            }
            else
            {
                return $"{time.Day}:{time.Month}:{time.Year}";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
