using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SkillMapping.Shared.Utilities
{
    public static class Helper
    {
        #region "Value from Auth"
        public static Guid userId = default;
        public static List<string>? userRoles = default;
        #endregion

        public static string RemoveNonNumeric(string input)
        {
            return Regex.Replace(input, "[^0-9]", ""); // Keep only numbers
        }
        public static string RemoveSpecialCharacters(string input)
        {
            return Regex.Replace(input, "[^a-zA-Z0-9]", "");
        }

        public static object GetProperty(object obj, string propertyName)
        {
            var property = obj.GetType().GetProperty(propertyName);
            return property!;
        }

        public static object GetPropertyValue(object obj, string propertyName)
        {
            var property = obj.GetType().GetProperty(propertyName);
            return property?.GetValue(obj)!;
        }

        public static object SetPropertyValue<T>(PropertyInfo? propertyName, string value, ref T obj)
        {
            if (propertyName != null && propertyName.CanWrite)
            {
                propertyName.SetValue(obj, value);
            }

            return obj!;
        }

        public static string GetDisplayName<T>(string propertyName)
        {
            var property = typeof(T).GetProperty(propertyName);
            if (property == null) return propertyName; // Fallback to property name

            var displayAttribute = property.GetCustomAttribute<DisplayAttribute>();
            return displayAttribute?.Name ?? propertyName;
        }
        public static int? GetDisplayOrder<T>(string propertyName)
        {
            var property = typeof(T).GetProperty(propertyName);
            if (property == null) return null;

            var displayAttribute = property.GetCustomAttribute<DisplayAttribute>();
            return displayAttribute?.Order ?? null;
        }

        public static bool IsValidDecimalRange(string value, decimal from = 0.000m, decimal to = 90.000m)
        {
            if (decimal.TryParse(value.Trim(), out decimal number))
            {
                return number >= from && number <= to;
            }
            return false;
        }

        /// <summary>
        /// date converted in UTC in DD/MM/YYYY or DD-MM-YYYY
        /// and not allow dates older than 01/01/2019 and future dates
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsValidUTCDate(string value)
        {
            string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy" }; // Allow both formats
            //return DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out _);

            // validate format
            if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                // not allow dates older than 01/01/2019 and future dates
                DateTime minDate = new DateTime(2019, 1, 1); // 01/01/2018
                DateTime today = DateTime.UtcNow.Date; // Today's date (UTC)

                return date >= minDate && date <= today; // Must be before 2018 OR in the future
            }
            return false; // Invalid format
        }

        public static bool IsValidTime24hFormat(string value)
        {
            if (TimeSpan.TryParseExact(value, @"h\:mm", CultureInfo.InvariantCulture, TimeSpanStyles.None, out _))
            {
                return true;
            }

            return false;
        }

        public static bool IsValidTimeExceed24hFormat(string value)
        {
            string[] parts = value.Split(':');

            //if (TimeSpan.TryParseExact(value, @"h\:mm", CultureInfo.InvariantCulture, TimeSpanStyles.None, out _))
            if (parts.Length == 2 && int.TryParse(parts[0], out int hours) && int.TryParse(parts[1], out int minutes))
            {
                double floatValue = hours + (minutes / 60.0);
                return true;
            }

            return false;
        }
        public static string FilterPath(string? filePath)
        {
            return filePath.Replace("wwwroot/", "");
        }
        public static string GetBetween(string source, string start, string end)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(start) || string.IsNullOrEmpty(end))
                return string.Empty;

            int startIndex = source.IndexOf(start);
            if (startIndex == -1)
                return string.Empty;
            startIndex += start.Length;

            int endIndex = source.IndexOf(end, startIndex);
            if (endIndex == -1)
                return string.Empty;

            return source.Substring(startIndex, endIndex - startIndex);
        }
        public static TTarget CopyProperties<TSource, TTarget>(TSource source, TTarget target)
        {
            if (source == null || target == null) return target;

            foreach (var prop in typeof(TSource).GetProperties())
            {
                var targetProp = typeof(TTarget).GetProperty(prop.Name);
                if (targetProp?.CanWrite != true) continue;

                try
                {
                    var sourceValue = prop.GetValue(source);
                    if (sourceValue == null) continue;

                    // Handle navigation properties
                    if (IsNavigationProperty(prop.PropertyType))
                    {
                        // Create new instance of target navigation property type
                        var targetNavType = targetProp.PropertyType;
                        
                        // Handle nullable types
                        if (targetNavType.IsGenericType && targetNavType.GetGenericTypeDefinition() == typeof(Nullable<>))
                        {
                            targetNavType = Nullable.GetUnderlyingType(targetNavType);
                        }
                        
                        if (targetNavType != null && targetNavType.IsClass && targetNavType != typeof(string))
                        {
                            try
                            {
                                var targetNavInstance = Activator.CreateInstance(targetNavType);
                                if (targetNavInstance != null)
                                {
                                    // Copy simple properties only (avoid recursive navigation)
                                    CopyPropertiesDirect(sourceValue, targetNavInstance);
                                    targetProp.SetValue(target, targetNavInstance);
                                }
                            }
                            catch
                            {
                                // Skip properties that can't be copied
                            }
                        }
                        continue;
                    }

                    SetPropertyValue(targetProp, target, sourceValue, prop.PropertyType);
                }
                catch
                {
                    // Skip properties that can't be copied
                }
            }
            return target;
        }

        private static bool IsNavigationProperty(Type propertyType)
        {
            return propertyType.IsClass && 
                   propertyType != typeof(string) &&
                   !propertyType.IsPrimitive &&
                   !propertyType.IsEnum &&
                   propertyType != typeof(DateTime) &&
                   propertyType != typeof(DateTime?) &&
                   propertyType != typeof(Guid) &&
                   propertyType != typeof(Guid?) &&
                   propertyType != typeof(decimal) &&
                   propertyType != typeof(decimal?);
        }

        private static void SetPropertyValue(System.Reflection.PropertyInfo targetProp, object target, object sourceValue, Type sourceType)
        {
            if (targetProp.PropertyType == sourceType)
            {
                targetProp.SetValue(target, sourceValue);
            }
            else if (targetProp.PropertyType.IsAssignableFrom(sourceType) || sourceType.IsAssignableFrom(targetProp.PropertyType))
            {
                targetProp.SetValue(target, sourceValue);
            }
        }

        private static void CopyPropertiesDirect(object source, object target)
        {
            if (source == null || target == null) return;

            var sourceType = source.GetType();
            var targetType = target.GetType();

            foreach (var sourceProp in sourceType.GetProperties())
            {
                var targetProp = targetType.GetProperty(sourceProp.Name);
                if (targetProp?.CanWrite != true) continue;

                try
                {
                    var sourceValue = sourceProp.GetValue(source);
                    if (sourceValue == null) continue;

                    // Direct copy for simple types
                    SetPropertyValue(targetProp, target, sourceValue, sourceProp.PropertyType);
                }
                catch
                {
                    // Skip properties that can't be copied
                }
            }
        }
        public static bool AreEqual<T>(T a, T b)
        {
            if (a == null || b == null) return false;

            foreach (var prop in typeof(T).GetProperties())
            {
                var aValue = prop.GetValue(a);
                var bValue = prop.GetValue(b);

                if (aValue == null && bValue == null) continue;

                if ((aValue == null && bValue != null) ||
                    (aValue != null && bValue == null) ||
                    !aValue.Equals(bValue))
                {
                    return false;
                }
            }

            return true;
        }

    }
}
