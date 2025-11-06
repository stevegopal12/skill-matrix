using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Users;

namespace SkillMapping.Client.Services.UserSetting
{
    public interface IUserSettingService : IService<UserSettingDTO>
    {
        Task<T?> GetUserSettingByUserId<T>(string key);
        Task<BaseResponse> SaveUserSettingAsync(Dictionary<string, object> newSettings);


    }
}
