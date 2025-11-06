using System;
using System.Collections.Generic;
using SkillMapping.Shared.DTOs.UserSkill;

namespace SkillMapping.Shared.DTOs.UserProject
{
    public class ProjectUserDetailDTO
    {
        public Guid UserProjectId { get; set; }
        public Guid UserProfileId { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; }
        
        // Job Information
        public Guid? JobId { get; set; }
        public string? JobName { get; set; }
        
        // Department Information
        public Guid? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        
        // User Skills
        public List<UserSkillDTO> Skills { get; set; } = new List<UserSkillDTO>();
        
        // Project Assignment Info
        public DateTime AssignedDate { get; set; }
        public Guid? AssignedBy { get; set; }
        public string? AssignedByName { get; set; }
    }
}
