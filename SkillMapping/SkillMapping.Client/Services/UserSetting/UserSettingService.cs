using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Users;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;

namespace SkillMapping.Client.Services.UserSetting
{
    public class UserSettingService : Service<UserSettingDTO>, IUserSettingService
    {
        public UserSettingService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
         : base(httpClientFactory, navigationManager, "usersetting")
        {
        }
        public async Task<T?> GetUserSettingByUserId<T>(string key)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/";
            
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);

            var userSettingDto = JsonHelper.DeserializeData<UserSettingDTO>(res.Data);

          
            if (userSettingDto != null)
            {
                var settingModel = UserSettingModel.FromJson(userSettingDto.Setting);
                return settingModel.GetSetting<T>(key);
            }
            return default;
        }
        /// <summary>
        /// var newSettings = new Dictionary<string, object>
        /// </summary>
        /// <param name="newSettings"></param>
        /// <returns></returns>
        public async Task<BaseResponse> SaveUserSettingAsync(Dictionary<string, object> newSettings)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/save";
            UserSettingModel settingModel = new UserSettingModel();

            foreach (var setting in newSettings)
            {
                settingModel.AddOrUpdateSetting(setting.Key, setting.Value);
            }
            var updatedSettingJson = JsonHelper.Serialize(settingModel.Settings);

            var settingDTO = new UserSettingDTO { Setting = updatedSettingJson };

            var content = new StringContent(JsonConvert.SerializeObject(settingDTO), null, "application/json");
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, content);
            return res;

            /*
            How to use
            var newSettings = new Dictionary<string, object>
                {
                    { "theme", "dark" },
                    { "language", "en" },
                    { "notifications", true },
                    { "companyId", Guid.NewGuid() },
                    { "roles", new List<string> { "Admin", "Editor", "Viewer" } },
                    { "permissions", new List<object> 
                        { 
                            new { Name = "Read", Allowed = true }, 
                            new { Name = "Write", Allowed = false } 
                        } 
                    }
                };
             
             */
        }
    }
}
