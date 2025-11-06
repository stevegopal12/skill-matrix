using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SkillMapping.Dal.Repositories.UserRoles
{
    public class UserRoleRepository : Repository<The_UserRoles>, IUserRoleRepository
    {
        private readonly UserManager<The_User> _userManager;

        public UserRoleRepository(ApplicationDbContext context, UserManager<The_User> userManager) : base(context)
        {
            _userManager = userManager;
        }

        public async Task<bool> CheckExistAsync(Guid userId, Guid roleId)
        {
            return await _dbContext.UserRoles.AnyAsync(x => x.UserId == userId && x.RoleId == roleId);
        }

        public async Task DeleteAllByUserIdAsync(Guid userId)
        {
            var entities = _dbContext.UserRoles.Where(x => x.UserId == userId);
            _dbContext.UserRoles.RemoveRange(entities);
            await _dbContext.SaveChangesAsync();
        }


        public async Task<List<string>> GetRolesByUserIdAsync(string userId)
        {
            var findUser = await _userManager.Users.FirstOrDefaultAsync(x => x.Id.ToString() == userId);
            if (findUser == null) { 
                return new List<string>();
            }
            var roles = await _userManager.GetRolesAsync(findUser);
            return roles.ToList();
        }

    }
}
