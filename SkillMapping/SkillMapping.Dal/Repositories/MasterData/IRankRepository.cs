using SkillMapping.Dal.Entities;

using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public interface IRankRepository : IRepository<Rank>
    {
        Task<Rank?> GetByUserProfileIdAsync(Guid userProfileId);
        Task<PagedResult<Rank>> GetRanksWithFiltersAsync(RankPageParameters pageParameters);
        Task<PagedResult<Rank>> GetPagedRankedAsync(
             Expression<Func<Rank, bool>> filter,
             Func<IQueryable<Rank>, IOrderedQueryable<Rank>> orderBy,
             int pageNumber,
             int pageSize);
    }
}
