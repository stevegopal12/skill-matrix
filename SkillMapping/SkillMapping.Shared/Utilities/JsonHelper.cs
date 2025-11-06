using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SkillMapping.Shared.Utilities
{
    public static class JsonHelper
    {
        /// <summary>
        /// Convert the JSON string to a T-type object.
        /// </summary>
        public static T? Deserialize<T>(string jsonString)
        {
            try
            {
                return JsonSerializer.Deserialize<T>(jsonString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                return default; 
            }
        }


        /// <summary>
        /// Convert a T-type object to a JSON string.
        /// </summary>
        public static string Serialize<T>(T data)
        {
            return JsonSerializer.Serialize(data);
        }
        /// <summary>
        /// Convert the object to a T-type object.
        /// </summary>
        public static T? DeserializeData<T>(object? data)
        {
            if (data == null)
                return default;

            return JsonSerializer.Deserialize<T>(data.ToString()!, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}
