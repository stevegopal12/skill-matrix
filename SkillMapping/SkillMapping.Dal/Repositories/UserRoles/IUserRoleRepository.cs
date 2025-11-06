using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;

namespace SkillMapping.Dal.Repositories.UserRoles
{
    public interface IUserRoleRepository : IRepository<The_UserRoles>
    {
        public Task<bool> CheckExistAsync(Guid userId, Guid roleId);
        public Task<List<string>> GetRolesByUserIdAsync(string userId);
        public Task DeleteAllByUserIdAsync(Guid userId);
    }
}
