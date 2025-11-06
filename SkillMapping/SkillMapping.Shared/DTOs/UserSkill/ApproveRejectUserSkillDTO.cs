using System;
using System.ComponentModel.DataAnnotations;
using SkillMapping.Shared.Enums;

namespace SkillMapping.Shared.DTOs.UserSkill
{
    public class ApproveRejectUserSkillDTO
    {
        [Required] public Guid UserSkillId { get; set; }
        [Required] public RequestStatus Status { get; set; } // Approved or Rejected
        public string? RejectionReason { get; set; } // Required if Status = Rejected
    }
}
