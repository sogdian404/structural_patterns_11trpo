using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace structural_patterns_11trpo.Converters
{
    public class StepToMargin : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            string str = "";
            if (value is int step)
            {
                if (step > 0)
                {
                    for (int i = 0; i < step; i++)
                    {
                        str += "ㅤㅤ";
                    }
                    str += "└─";
                }
                
            }
            return str;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
