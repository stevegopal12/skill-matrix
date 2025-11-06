using System;
using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.Employees
{
    public class EmployeeDTO
    {
        public Guid Id { get; set; }
        
        [Required(ErrorMessage = "Employee name is required.")]
        [StringLength(200, ErrorMessage = "Employee name cannot exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "Employee name must be at least 2 characters.")]
        public string UserName { get; set; }
        
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters.")]
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public Guid? DeletedBy { get; set; }
        public bool IsActive { get; set; }
        
        // Profile information
        [Required(ErrorMessage = "Job is required.")]
        public Guid? JobId { get; set; }
        public string? JobTitle { get; set; }
        
        [Required(ErrorMessage = "Department is required.")]
        public Guid? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public Guid? UserProfileId { get; set; }
        public List<EmployeeSkillDTO> Skills { get; set; } = new List<EmployeeSkillDTO>();
        public List<string> MissingSkills { get; set; } = new List<string>();
        // Error properties for validation
        public bool UserNameError { get; set; }
        public bool EmailError { get; set; }
        public bool JobIdError { get; set; }
        public bool DepartmentIdError { get; set; }
    }
}
