using SkillMapping.Shared.DTOs.Employees;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class RankDTO
    {
        public Guid Id { get; set; }

        public Guid UserProfileId { get; set; }
    
        public int TotalPoint { get; set; }
        public int TotalBadgePassed { get; set; }
        public int CurrentRank { get; set; }
        public virtual EmployeeDTO UserProfile { get; set; }
    }
}
