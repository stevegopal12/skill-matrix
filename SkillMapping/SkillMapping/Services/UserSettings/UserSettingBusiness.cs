using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.User;
using SkillMapping.Dal.Repositories.UserSettings;
using SkillMapping.Helpers;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Users;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.Services.UserSettings
{
    public class UserSettingBusiness : BaseBusiness, IUserSettingBusiness
    {
        private readonly IUserSettingRepository _userSettingRepository;
        private readonly IEntityConverter<UserSettingDTO, The_UserSetting> _entityConverter;
        private readonly IUserRepository _userRepository;
        private ILogger<UserSettingBusiness> _logger;
        public UserSettingBusiness(IUserSettingRepository userSettingRepository, ICurrentUserBusiness currentUserBusiness, IUserRepository userRepository, ILogger<UserSettingBusiness> logger) : base(currentUserBusiness, logger)
        {
            _logger = logger;
            _userSettingRepository = userSettingRepository;
            _userRepository = userRepository;
            _entityConverter = new GenericEntityConverter<UserSettingDTO, The_UserSetting>(_currentUser);
        }

        public async Task<BaseResponse> GetSettingByUserIdAsync()
        {
            try
            {
   
                Guid currentUser = Guid.Parse(_currentUser.GetCurrentUserId());
                var res = await _userSettingRepository.GetSettingByUserIdAsync(currentUser);
                return SuccessResponse(res);
            }
            catch (Exception ex) { 
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> SaveUserSettingAsync(UserSettingDTO settingModel)
        {
            try
            {

                Guid currentUser = Guid.Parse(_currentUser.GetCurrentUserId());

                var userSetting = await _userSettingRepository.GetSettingByUserIdAsync(currentUser);
                if (userSetting != null) {
                    // Ensure the new value is updated for an existing key. 
                    // If the key does not exist, add the new key and its value to the settings.
                    var existingSettings = UserSettingModel.FromJson(userSetting.Setting);
                    var newSettings = UserSettingModel.FromJson(settingModel.Setting);

                    foreach (var setting in newSettings.Settings)
                    {
                        existingSettings.AddOrUpdateSetting(setting.Key, setting.Value);
                    }

                    userSetting.Setting = JsonHelper.Serialize(existingSettings.Settings);

                    await _userSettingRepository.SaveUserSettingAsync(userSetting);
                    return SuccessResponse(userSetting);

                }
                else
                {
                    The_UserSetting setting = new ();
                    setting = _entityConverter.ToEntity(settingModel, setting);
                    setting.UserId = currentUser;
                    await _userSettingRepository.SaveUserSettingAsync(setting);
                    return SuccessResponse(setting);
                }
              
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
    }
}
