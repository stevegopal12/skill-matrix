using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Entities.Paging;
using SkillMapping.Dal.Repositories.UserSettings;
using SkillMapping.Repository.Generic;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public class JobRepository : Repository<Job>, IJobRepository
    {
        public JobRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
