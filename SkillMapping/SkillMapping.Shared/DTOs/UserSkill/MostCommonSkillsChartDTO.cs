using System.Collections.Generic;

namespace SkillMapping.Shared.DTOs.UserSkill
{
    public class MostCommonSkillsChartDTO
    {
        public List<string> Labels { get; set; } = new List<string>();
        public List<int> Data { get; set; } = new List<int>();
    }
}
