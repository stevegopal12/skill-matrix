using System;
using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class QuestDTO
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Badge is required.")]
        public Guid BadgeId { get; set; }
        public bool BadgeIdError { get; set; }
        public string? BadgeName { get; set; }

        [Required(ErrorMessage = "Skill is required.")]
        public Guid SkillId { get; set; }
        public bool SkillIdError { get; set; }
        public string? SkillName { get; set; }

        [Required(ErrorMessage = "Skill Level is required.")]
        public Guid SkillLevelId { get; set; }
        public bool SkillLevelIdError { get; set; }
        public string? SkillLevelName { get; set; }

        public bool? IsDeleted { get; set; } = false;

        // Navigation properties for display
        public BadgeDTO? Badge { get; set; }
        public SkillDTO? Skill { get; set; }
        public MasterDataDTO? SkillLevel { get; set; }
    }
}
