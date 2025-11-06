using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs.Paging;
using Microsoft.EntityFrameworkCore;

namespace SkillMapping.Dal.Repositories.UserProject
{
    public class UserProjectRepository : Repository<Entities.UserProject>, IUserProjectRepository
    {
        public UserProjectRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<Entities.UserProject>> GetProjectUsersAsync(Guid projectId, PageParameters pageParameters)
        {
            return await _dbContext.Set<Entities.UserProject>()
                .Where(up => up.ProjectId == projectId && up.IsDeleted != true)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.Job)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.Department)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.UserSkills)
                        .ThenInclude(us => us.Skill)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.UserSkills)
                        .ThenInclude(us => us.SkillLevel)
                .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
                .Take(pageParameters.PageSize)
                .ToListAsync();
        }

        public async Task<List<Entities.UserProject>> GetUserProjectsAsync(Guid userProfileId, PageParameters pageParameters)
        {
            return await _dbContext.Set<Entities.UserProject>()
                .Where(up => up.UserProfileId == userProfileId && up.IsDeleted != true)
                .Include(up => up.Project)
                .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
                .Take(pageParameters.PageSize)
                .ToListAsync();
        }

        public async Task<bool> ExistsUserInProjectAsync(Guid userProfileId, Guid projectId)
        {
            return await _dbContext.Set<Entities.UserProject>()
                .AnyAsync(up => up.UserProfileId == userProfileId && 
                               up.ProjectId == projectId && 
                               up.IsDeleted != true);
        }

        public async Task<Entities.UserProject?> GetUserProjectAsync(Guid userProfileId, Guid projectId)
        {
            return await _dbContext.Set<Entities.UserProject>()
                .FirstOrDefaultAsync(up => up.UserProfileId == userProfileId && 
                                          up.ProjectId == projectId && 
                                          up.IsDeleted != true);
        }

        public async Task<List<Entities.UserProject>> GetProjectUsersWithDetailsAsync(Guid projectId, PageParameters pageParameters)
        {
            return await _dbContext.Set<Entities.UserProject>()
                .Where(up => up.ProjectId == projectId && up.IsDeleted != true)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.Job)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.Department)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.UserSkills.Where(us => us.IsDeleted != true && us.Status == SkillMapping.Shared.Enums.RequestStatus.Approved))
                        .ThenInclude(us => us.Skill)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.UserSkills.Where(us => us.IsDeleted != true && us.Status == SkillMapping.Shared.Enums.RequestStatus.Approved))
                        .ThenInclude(us => us.SkillLevel)
                .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
                .Take(pageParameters.PageSize)
                .ToListAsync();
        }
    }
}
