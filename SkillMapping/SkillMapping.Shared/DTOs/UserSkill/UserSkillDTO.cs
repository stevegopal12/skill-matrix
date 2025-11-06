using System;
using System.ComponentModel.DataAnnotations;
using SkillMapping.Shared.Enums;

namespace SkillMapping.Shared.DTOs.UserSkill
{
    public class UserSkillDTO
    {
        public Guid Id { get; set; }
        
        [Required] 
        public Guid UserProfileId { get; set; }
        public string UserName { get; set; }
        
        [Required] 
        public Guid SkillId { get; set; }
        public string SkillName { get; set; }
        
        [Required] 
        public Guid SkillLevelId { get; set; }
        public string SkillLevelName { get; set; }
        public int? DisplayOrder { get; set; }
        
        [Required] 
        public RequestStatus Status { get; set; }
        public string StatusName { get; set; }
        public string? RejectionReason { get; set; }
        public string? Certification { get; set; }
        public Guid? ApprovedById { get; set; }
        public string? ApprovedByUserName { get; set; }
        public DateTime? ApprovedDate { get; set; }
        
    }
}
