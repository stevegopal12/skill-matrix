using System;

namespace SkillMapping.Shared.DTOs.UserSkill
{
    public class MostCommonSkillDTO
    {
        public Guid SkillId { get; set; }
        public string SkillName { get; set; }
        public int UserCount { get; set; }
    }
}
