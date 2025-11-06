using System;
using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.UserSkill
{
    public class CreateUserSkillRequestDTO
    {
        [Required] public Guid UserProfileId { get; set; }
        [Required] public Guid SkillId { get; set; }
        [Required] public Guid SkillLevelId { get; set; }
        public string? Certification { get; set; }
    }
}
