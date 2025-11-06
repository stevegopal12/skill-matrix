using SkillMapping.Configuration;
using SkillMapping.Services.UserSettings;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Users;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class UserSettingAPI
    {
        public UserSettingAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/usersetting").WithMetadata(new ApiAuthorizeAttribute());


            routeBuilder.MapGet("/", GetUserSettingByUserId);
            routeBuilder.MapPost("/save", SaveUserSettingAsync);
        }
        private static async Task<BaseResponse> GetUserSettingByUserId([FromServices] IUserSettingBusiness userSettingBusiness)
        {
            var userSetting = await userSettingBusiness.GetSettingByUserIdAsync();
            return userSetting;
        }
        private static async Task<BaseResponse> SaveUserSettingAsync([FromBody]UserSettingDTO userSetting,[FromServices] IUserSettingBusiness userSettingBusiness)
        {
            var result = await userSettingBusiness.SaveUserSettingAsync(userSetting);
            return result;
        }
    }
}
