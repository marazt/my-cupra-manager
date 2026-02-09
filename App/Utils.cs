using System.Globalization;

namespace App;

public static class Utils
{
    public static readonly string InsufficientData = "Insufficient data. Please, fill in values in Trips section.";

    extension(double? value)
    {
        public decimal? DoubleToDecimal()
        {
            return value.HasValue ? Convert.ToDecimal(value.Value) : (decimal?)null;
        }

        public string RoundDoubleToDecimalString()
        {
            var newValue = value.DoubleToDecimal();
            return newValue != null ? Math.Round(newValue.Value, 2).ToString(CultureInfo.InvariantCulture) : InsufficientData;
        }

        public decimal RoundDoubleToDecimal()
        {
            var newValue = value.DoubleToDecimal();
            return newValue != null ? Math.Round(newValue.Value, 2) : 0;
        }
    }

    extension(DateTime value)
    {
        public string FormatToCompressedDatetime() => value.ToString("yyyy.MM.dd.HH.mm");

        public string FormatToDatetime() => value.ToString("dd.MM.yyyy HH:mm:ss");

        public string FormatToDate() => value.ToString("dd.MM.yyyy");
    }
}
