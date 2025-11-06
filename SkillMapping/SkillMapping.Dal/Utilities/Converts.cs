// https://adamprescott.net/2013/07/17/convert-latitudelongitude-between-decimal-and-degreesminutesseconds-in-c/

using System.Globalization;
using Microsoft.SqlServer.Server;

namespace SkillMapping.Dal.Helpers
{
    public class Converts
    {
        public static int ExtractDegrees(decimal? value)
        {
            return value != null ? (int)value : 0;
        }

        public static int ExtractMinutes(decimal? value)
        {
            if (value == null) return 0;
            value = Math.Abs(value.Value);
            return (int)((value - ExtractDegrees(value)) * 60);
        }

        public static int ExtractSeconds(decimal? value)
        {
            if (value == null) return 0;
            value = Math.Abs(value.Value);
            decimal minutes = (value.Value - ExtractDegrees(value)) * 60;
            return (int)Math.Round((minutes - ExtractMinutes(value)) * 60);
        }

        public static double TimeElapsedFormular(string timeElapsed)
        {
            string[] parts = timeElapsed.Split(':');
            if (parts.Length == 2 && int.TryParse(parts[0], out int hours) && int.TryParse(parts[1], out int minutes))
            {
                double totalHours = hours + (minutes / 60.0);
                return Math.Round(totalHours, 1);
            }

            return 0;
        }

        public static object GetPropertyValue(object obj, string propertyName)
        {
            var property = obj.GetType().GetProperty(propertyName);
            return property?.GetValue(obj)!;
        }

    }
}
