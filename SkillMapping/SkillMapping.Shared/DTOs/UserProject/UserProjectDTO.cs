using System;
using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.UserProject
{
    public class UserProjectDTO
    {
        public Guid Id { get; set; }
        
        [Required(ErrorMessage = "User is required.")]
        public Guid UserProfileId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        
        [Required(ErrorMessage = "Project is required.")]
        public Guid ProjectId { get; set; }
        public string? ProjectName { get; set; }
    }
}
