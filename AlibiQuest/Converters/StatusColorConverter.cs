using System.Globalization;

namespace AlibiQuest.Converters
{
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var status = value as string;
            return status?.ToLower() switch
            {
                "active" => Colors.Green,
                "cancelled" => Colors.Red,
                "completed" => Colors.Gray,
                _ => Colors.White
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}