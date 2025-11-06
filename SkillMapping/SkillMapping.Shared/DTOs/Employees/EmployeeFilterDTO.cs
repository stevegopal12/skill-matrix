using System;
using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.Employees
{
    public class EmployeeFilterDTO
    {
        /// <summary>
        /// Filter by username (partial match)
        /// </summary>
        public string? Username { get; set; }

        /// <summary>
        /// Filter by department ID
        /// </summary>
        public Guid? DepartmentId { get; set; }

        /// <summary>
        /// Filter by skill ID
        /// </summary>
        public Guid? SkillId { get; set; }

        /// <summary>
        /// Page number (1-based)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Page size
        /// </summary>
        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int PageSize { get; set; } = 10;

    }
}
