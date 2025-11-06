using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.UserSettings
{
    public interface IUserSettingRepository : IRepository<The_UserSetting>
    {
        Task<The_UserSetting?> GetSettingByUserIdAsync(Guid userId);
        Task SaveUserSettingAsync(The_UserSetting userSetting);
    }
}
