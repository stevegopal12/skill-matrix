using System;

namespace SkillMapping.Shared.DTOs.Employees
{
    public class EmployeeSkillDTO
    {
        public Guid Id { get; set; }
        public Guid SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public Guid? SkillLevelId { get; set; }
        public string? SkillLevelName { get; set; }
    }
}
