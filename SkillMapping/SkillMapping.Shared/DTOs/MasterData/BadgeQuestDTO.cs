using SkillMapping.Shared.DTOs.Employees;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class BadgeQuestDTO
    {

        public Guid Id { get; set; }

        public Guid QuestId { get; set; }

        public Guid UserProfileId { get; set; }
        public Guid BadgeId { get; set; }

        public bool Passed { get; set; } = false;

        public bool? IsDeleted { get; set; } = false;

        public QuestDTO? Quest { get; set; }
        public virtual EmployeeDTO? UserProfile { get; set; }
        public virtual BadgeDTO? Badge { get; set; }
    }
}
