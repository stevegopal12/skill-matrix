using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public class CertificationTypeRepository : Repository<CertificationType>, ICertificationTypeRepository
    {
        public CertificationTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
