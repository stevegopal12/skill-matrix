using SkillMapping.Dal.Entities;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Users;

namespace SkillMapping.Services.UserSettings
{
    public interface IUserSettingBusiness
    {
        /// <summary>
        /// If this function Return null we will get Firt Company in List Company Table. 
        /// Else Get company Infor by JSON string Setting in UserSetting 
        /// </summary>
        /// <returns></returns>
        Task<BaseResponse> GetSettingByUserIdAsync();
        Task<BaseResponse> SaveUserSettingAsync(UserSettingDTO settingModel);
    }
}
