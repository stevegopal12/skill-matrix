using System;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class UserQuestDTO
    {
        public Guid QuestId { get; set; }
        public string SkillName { get; set; }
        public string SkillLevelName { get; set; }
        public bool Passed { get; set; }
    }
}
