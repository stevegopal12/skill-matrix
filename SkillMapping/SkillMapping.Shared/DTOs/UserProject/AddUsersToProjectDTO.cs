using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.UserProject
{
    public class AddUsersToProjectDTO
    {
        [Required(ErrorMessage = "Project is required.")]
        public Guid ProjectId { get; set; }
        
        [Required(ErrorMessage = "User Profile are required.")]
        [MinLength(1, ErrorMessage = "At least one user must be specified.")]
        public List<Guid> UserProfileIds { get; set; } = new List<Guid>();
    }
}
