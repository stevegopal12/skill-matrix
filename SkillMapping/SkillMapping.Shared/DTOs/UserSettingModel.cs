using SkillMapping.Shared.Utilities;

namespace SkillMapping.Shared.DTOs
{
    /// <summary>
    /// Represents a dynamic user settings model where settings are stored as key-value pairs.
    /// </summary>
    public class UserSettingModel
    {

        public Dictionary<string, object> Settings { get; set; } = new();
        /// <summary>
        /// Creates an instance of UserSettingModel from a JSON string.
        /// </summary>
        /// <param name="json">The JSON string representing user settings.</param>
        /// <returns>A UserSettingModel instance.</returns>
        public static UserSettingModel FromJson(string json)
        {
            var model = new UserSettingModel();
            var jsonObject = JsonHelper.Deserialize<Dictionary<string, object>>(json);

            if (model != null )
            {
  
                model.Settings = jsonObject;
            }

            return model;
        }
        /// <summary>
        /// Adds or updates a setting. If the key exists, its value is updated; otherwise, a new key-value pair is added.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="key">The key of the setting.</param>
        /// <param name="value">The value of the setting.</param>
        public void AddOrUpdateSetting<T>(string key, T value)
        {
            Settings[key] = value;
        }
        /// <summary>
        /// Retrieves a setting value by key and converts it to the specified type.
        /// </summary>
        /// <typeparam name="T">The expected type of the setting value.</typeparam>
        /// <param name="key">The key of the setting.</param>
        /// <returns>The setting value converted to the specified type, or null if the key does not exist.</returns>
        public T? GetSetting<T>(string key)
        {
            if (Settings.TryGetValue(key, out var value))
            {
                return JsonHelper.Deserialize<T>(JsonHelper.Serialize(value));
            }
            return default;
        }
    }
    /*
        🔹 **Usage Guide for UserSettingModel**
        
        📌 Retrieve(GET) Settings from a JSON String
        
        string jsonString = "{ \"CompanyId\": \"123e4567-e89b-12d3-a456-426614174000\" }";
        var settingModel = UserSettingModel.FromJson(jsonString);

        Guid? companyId = settingModel.GetSetting<Guid>("CompanyId");

        ➡ **Result:**
        {
            "CompanyId": "123e4567-e89b-12d3-a456-426614174000"
        }

        ----------------------------------------

        📌 Save a Single Key-Value Pair
        
        var settingModel = new UserSettingModel();
        settingModel.AddOrUpdateSetting("CompanyId", Guid.NewGuid());

        string jsonString = JsonHelper.Serialize(settingModel.Settings);
        Console.WriteLine(jsonString);

        ➡ **Result:**
        {
            "CompanyId": "123e4567-e89b-12d3-a456-426614174000"
        }

        ----------------------------------------

        📌  Save Multiple Key-Value Pairs
        
        var userSettings = new UserSettingModel();
        userSettings.AddOrUpdateSetting("theme", "dark");
        userSettings.AddOrUpdateSetting("language", "en");
        userSettings.AddOrUpdateSetting("notifications", true);

        string jsonString = JsonHelper.Serialize(userSettings.Settings);
        Console.WriteLine(jsonString);

        ➡ **Result:**
        {
            "theme": "dark",
            "language": "en",
            "notifications": true
        }

        ----------------------------------------

        📌 Save a List of Objects (e.g., Comments)
        
        var userSettings = new UserSettingModel();
        var comments = new List<object>
        {
            new { user = "Bob", message = "Great article!" },
            new { user = "Charlie", message = "Very helpful, thanks!" }
        };
        userSettings.AddOrUpdateSetting("comments", comments);

        string jsonString = JsonHelper.Serialize(userSettings.Settings);
        Console.WriteLine(jsonString);

        ➡ **Result:**
        {
            "comments": [
                {
                    "user": "Bob",
                    "message": "Great article!"
                },
                {
                    "user": "Charlie",
                    "message": "Very helpful, thanks!"
                }
            ]
        }

    
        ----------------------------------------

     📌 Save and Retrieve a DTO (Complex Object)

        var userSettings = new UserSettingModel();

        // Create and save a UserProfileDTO object
        var userProfile = new UserProfileDTO
        {
            Name = "John Doe",
            Age = 30,
            Email = "john.doe@example.com"
        };
        
        userSettings.AddOrUpdateSetting("UserProfile", userProfile);

        string jsonString = JsonHelper.Serialize(userSettings.Settings);
        Console.WriteLine(jsonString);

        ➡ **Result:**
        {
            "UserProfile": {
                "Name": "John Doe",
                "Age": 30,
                "Email": "john.doe@example.com"
            }
        }
    */
}
