using SkillMapping.Dal.Entities;

using SkillMapping.Repository.Generic;
using Microsoft.EntityFrameworkCore;


namespace SkillMapping.Dal.Repositories.UserSettings
{
    public class UserSettingRepository : Repository<The_UserSetting>, IUserSettingRepository
    {
        public UserSettingRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<The_UserSetting?> GetSettingByUserIdAsync(Guid userId)
        {
            IQueryable<The_UserSetting> query = _dbSet;
            return await query.FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task SaveUserSettingAsync(The_UserSetting userSetting)
        {

            var existingSetting = await GetSettingByUserIdAsync(userSetting.UserId);

            if (existingSetting == null)
            {
           
                await _dbSet.AddAsync(userSetting);
            }
            else
            {
       
                _dbContext.Entry(existingSetting).CurrentValues.SetValues(userSetting);
            }

            await SaveChangeAsync(userSetting, true);
        }
    }
}
