using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs
{
    public class ProjectReadinessScoreDTO
    {
        public Guid JobId { get; set; }
        public int TotalEmployees { get; set; }
        public int PassedEmployees { get; set; }
        public int passedPercent { get; set; }
    }
}
