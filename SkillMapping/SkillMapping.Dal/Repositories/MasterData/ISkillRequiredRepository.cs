using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Entities.Paging;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public interface ISkillRequiredRepository : IRepository<SkillRequired>
    {
        Task<ProjectReadinessScoreDTO> GetPercentPassedByJobAsync(Guid jobId);
        Task<List<The_User>> GetMatchedUsersByJobAsync(Guid jobId,bool notMatch = false);
        Task<List<The_User>> GetAllUsersByJobAsync(Guid jobId);
    }
}
