using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.Enums;
using SkillMapping.Dal.Entities.Paging;

namespace SkillMapping.Dal.Repositories.UserSkillRepo
{
    public interface IUserSkillRepository : IRepository<Entities.UserSkill>
    {
        Task<bool> ExistsPendingRequestAsync(Guid userProfileId, Guid skillId);
        Task<bool> ExistsPendingRequestForSkillAsync(Guid userProfileId, Guid skillId);
        Task<bool> ExistsApprovedRequestAsync(Guid userProfileId, Guid skillId, Guid skillLevelId);
        Task<bool> ExistsApprovedOrPendingRequestAsync(Guid userProfileId, Guid skillId, Guid skillLevelId);
        Task<IEnumerable<Entities.UserSkill>> GetPendingRequestsAsync();
        Task<Entities.UserSkill?> GetByIdWithIncludesAsync(Guid id);
        Task<IEnumerable<Entities.UserSkill>> GetByStatusAsync(RequestStatus? status);
        Task<IEnumerable<Entities.UserSkill>> GetAllWithIncludesAsync();
        Task<PagedResult<Entities.UserSkill>> GetPagedAsync(RequestStatus? status, int pageNumber, int pageSize);
        Task<PagedResult<Entities.UserSkill>> GetPendingRequestsPagedAsync(int pageNumber, int pageSize);
        Task<Dictionary<RequestStatus, int>> GetCountByStatusAsync();
        Task<IEnumerable<Entities.UserSkill>> GetApprovedSkillsByUserAsync(Guid userProfileId);
        Task<IEnumerable<object>> GetMostCommonSkillsAsync(int count = 10);
    }
}
