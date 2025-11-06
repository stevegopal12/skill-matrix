using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class SkillRequiredDTO
    {
        public Guid Id { get; set; }
        public bool IsHighestAchieved { get; set; }
        // Job
        [Required(ErrorMessage = "Job is required.")]
        public Guid? JobId { get; set; }
        public bool JobIdError { get; set; }
        public string? JobName { get; set; }

        // Skill
        [Required(ErrorMessage = "Skill is required.")]
        public Guid? SkillId { get; set; }
        public bool SkillIdError { get; set; }
        public string? SkillName { get; set; }

        // Required Level
        [Required(ErrorMessage = "Required Level is required.")]
        public Guid? RequiredLevelId { get; set; }
        public bool RequiredLevelIdError { get; set; }
        public string? RequiredLevelName { get; set; }

        // Soft delete
        public bool? IsDeleted { get; set; } = false;

        // Navigation references (optional)
        public JobDTO? Job { get; set; }
        public SkillDTO? Skill { get; set; }
        public MasterDataDTO? RequiredLevel { get; set; }
    }
}
