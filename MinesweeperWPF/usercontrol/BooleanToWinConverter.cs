using System;
using System.Globalization;
using System.Windows.Data;

namespace MinesweeperWPF
{
    public class BooleanToWinConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isWin)
            {
                return isWin ? "Победа" : "Поражение";
            }
            return "Неизвестно";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}