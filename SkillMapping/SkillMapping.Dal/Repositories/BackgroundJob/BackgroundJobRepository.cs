using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.BackgroundJob;
using SkillMapping.Repository.Generic;

namespace SkillMapping.Dal.Repositories.EventType
{
    public class BackgroundJobRepository : Repository<The_BackgroundJob>, IBackgroundJobRepository
    {
        public BackgroundJobRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
