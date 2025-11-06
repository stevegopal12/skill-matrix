using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Dal.Repositories.UserProject
{
    public interface IUserProjectRepository : IRepository<Entities.UserProject>
    {
        Task<List<Entities.UserProject>> GetProjectUsersAsync(Guid projectId, PageParameters pageParameters);
        Task<List<Entities.UserProject>> GetUserProjectsAsync(Guid userProfileId, PageParameters pageParameters);
        Task<bool> ExistsUserInProjectAsync(Guid userProfileId, Guid projectId);
        Task<Entities.UserProject?> GetUserProjectAsync(Guid userProfileId, Guid projectId);
        Task<List<Entities.UserProject>> GetProjectUsersWithDetailsAsync(Guid projectId, PageParameters pageParameters);
    }
}