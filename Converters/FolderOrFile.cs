using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace structural_patterns_11trpo.Converters
{
    public class FolderOrFile : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            string str = "";
            if (value is bool isDir)
            {
                if (isDir)
                {
                    str = "📁";
                }
                else
                {
                    str = "📄";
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
