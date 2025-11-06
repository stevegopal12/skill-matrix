using Microsoft.Extensions.Configuration;

namespace SkillMapping.Shared.Utilities
{
    public static class AppConfig
    {
        public static IConfigurationRoot GetConfigure()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"), optional: false, reloadOnChange: true)
                .Build();
            return configuration;
        }

        private static IConfiguration? _configuration = null;
        public static string GetSessionByName(string sessionName, string key)
        {
            if (_configuration == null)
            {
                _configuration = GetConfigure();
            }
            return _configuration.GetSection(sessionName).GetValue<string>(key) ?? "";
        }
        public static void ResetStaticConfig()
        {
            _configuration = null;
            GetSessionByName("", "");
        }

        public static string GetConnectionString(string DataSource)
        {
            return GetSessionByName("ConnectionStrings", DataSource);
        }

        public static string GetAPIKeys(string DataSource)
        {
            return GetSessionByName("APIKeys", DataSource);
        }
        public static string GetAppSettings(string DataSource)
        {
            return GetSessionByName("AppSettings", DataSource);
        }
        public static string GetPowerbiCredentialSetting(string DataSource)
        {
            return GetSessionByName("PowerBiCredential", DataSource);
        }

        public static string GetPowerbiSetting(string DataSource)
        {
            return GetSessionByName("PowerBi", DataSource);
        }

    }
}
