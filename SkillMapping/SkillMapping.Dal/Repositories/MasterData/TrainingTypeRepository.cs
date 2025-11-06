using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public class TrainingTypeRepository : Repository<TrainingType>, ITrainingTypeRepository
    {
        public TrainingTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
