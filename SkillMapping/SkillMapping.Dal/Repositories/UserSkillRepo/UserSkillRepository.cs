using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using Microsoft.EntityFrameworkCore;
using SkillMapping.Shared.Enums;
using SkillMapping.Dal.Entities.Paging;

namespace SkillMapping.Dal.Repositories.UserSkillRepo
{
    public class UserSkillRepository : Repository<Entities.UserSkill>, IUserSkillRepository
    {
        public UserSkillRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsPendingRequestAsync(Guid userProfileId, Guid skillId)
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .AnyAsync(us => us.UserProfileId == userProfileId &&
                               us.SkillId == skillId &&
                               us.Status == RequestStatus.Pending &&
                               us.IsDeleted != true);
        }

        public async Task<bool> ExistsPendingRequestForSkillAsync(Guid userProfileId, Guid skillId)
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .AnyAsync(us => us.UserProfileId == userProfileId &&
                               us.SkillId == skillId &&
                               us.Status == RequestStatus.Pending &&
                               us.IsDeleted != true);
        }

        public async Task<bool> ExistsApprovedRequestAsync(Guid userProfileId, Guid skillId, Guid skillLevelId)
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .AnyAsync(us => us.UserProfileId == userProfileId &&
                               us.SkillId == skillId &&
                               us.SkillLevelId == skillLevelId &&
                               us.Status == RequestStatus.Approved &&
                               us.IsDeleted != true);
        }

        public async Task<bool> ExistsApprovedOrPendingRequestAsync(Guid userProfileId, Guid skillId, Guid skillLevelId)
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .AnyAsync(us => us.UserProfileId == userProfileId &&
                               us.SkillId == skillId &&
                               us.SkillLevelId == skillLevelId &&
                               (us.Status == RequestStatus.Approved || us.Status == RequestStatus.Pending) &&
                               us.IsDeleted != true);
        }

        public async Task<IEnumerable<Entities.UserSkill>> GetPendingRequestsAsync()
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .Include(us => us.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(us => us.Skill)
                .Include(us => us.SkillLevel)
                .Include(us => us.ApprovedBy)
                .Where(us => us.Status == RequestStatus.Pending && us.IsDeleted != true)
                .ToListAsync();
        }

        public async Task<Entities.UserSkill?> GetByIdWithIncludesAsync(Guid id)
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .Include(us => us.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(us => us.Skill)
                .Include(us => us.SkillLevel)
                .Include(us => us.ApprovedBy)
                .FirstOrDefaultAsync(us => us.Id == id && us.IsDeleted != true);
        }

        public async Task<IEnumerable<Entities.UserSkill>> GetByStatusAsync(RequestStatus? status)
        {
            var query = _dbContext.Set<Entities.UserSkill>()
                .Include(us => us.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(us => us.Skill)
                .Include(us => us.SkillLevel)
                .Include(us => us.ApprovedBy)
                .Where(us => us.IsDeleted != true);

            if (status.HasValue)
            {
                query = query.Where(us => us.Status == status.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Entities.UserSkill>> GetAllWithIncludesAsync()
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .Include(us => us.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(us => us.Skill)
                .Include(us => us.SkillLevel)
                .Include(us => us.ApprovedBy)
                .Where(us => us.IsDeleted != true)
                .ToListAsync();
        }

        public async Task<PagedResult<Entities.UserSkill>> GetPagedAsync(RequestStatus? status, int pageNumber, int pageSize)
        {
            var query = _dbContext.Set<Entities.UserSkill>()
                .Include(us => us.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(us => us.Skill)
                .Include(us => us.SkillLevel)
                .Include(us => us.ApprovedBy)
                .Where(us => us.IsDeleted != true);

            if (status.HasValue)
            {
                query = query.Where(us => us.Status == status.Value);
            }

            int totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(us => us.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Entities.UserSkill>
            {
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                Items = items
            };
        }

        public async Task<PagedResult<Entities.UserSkill>> GetPendingRequestsPagedAsync(int pageNumber, int pageSize)
        {
            var query = _dbContext.Set<Entities.UserSkill>()
                .Include(us => us.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(us => us.Skill)
                .Include(us => us.SkillLevel)
                .Include(us => us.ApprovedBy)
                .Where(us => us.Status == RequestStatus.Pending && us.IsDeleted != true);

            int totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(us => us.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Entities.UserSkill>
            {
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                Items = items
            };
        }

        public async Task<Dictionary<RequestStatus, int>> GetCountByStatusAsync()
        {
            var counts = await _dbContext.Set<Entities.UserSkill>()
                .Where(us => us.IsDeleted != true)
                .GroupBy(us => us.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var result = new Dictionary<RequestStatus, int>();
            
            // Initialize all statuses with 0
            foreach (RequestStatus status in Enum.GetValues(typeof(RequestStatus)))
            {
                result[status] = 0;
            }

            // Update with actual counts
            foreach (var count in counts)
            {
                result[count.Status] = count.Count;
            }

            return result;
        }

        public async Task<IEnumerable<Entities.UserSkill>> GetApprovedSkillsByUserAsync(Guid userProfileId)
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .Include(us => us.Skill)
                .Include(us => us.SkillLevel)
                .Include(us => us.ApprovedBy)
                .Where(us => us.UserProfileId == userProfileId &&
                           us.Status == RequestStatus.Approved &&
                           us.IsDeleted != true)
                .GroupBy(us => us.SkillId)
                .Select(g => g.OrderByDescending(us => us.SkillLevel.DisplayOrder).First())
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetMostCommonSkillsAsync(int count = 10)
        {
            return await _dbContext.Set<Entities.UserSkill>()
                .Include(us => us.Skill)
                .Where(us => us.Status == RequestStatus.Approved && us.IsDeleted != true)
                .GroupBy(us => us.SkillId)
                .Select(g => new
                {
                    SkillId = g.Key,
                    SkillName = g.First().Skill.SkillName,
                    UserCount = g.Select(us => us.UserProfileId).Distinct().Count(),
                })
                .OrderByDescending(x => x.UserCount)
                .Take(count)
                .ToListAsync();
        }
    }
}
