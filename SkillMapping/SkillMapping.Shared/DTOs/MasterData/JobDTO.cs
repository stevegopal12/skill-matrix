using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class JobDTO
    {
       public Guid Id { get; set; }

        [Required(ErrorMessage = "Job name is required.")]
        [StringLength(200, ErrorMessage = "Job name cannot exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "Job name must be at least 2 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Job Description is required.")]
        [StringLength(200, ErrorMessage = "Job Description cannot exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "Job Description must be at least 2 characters.")]
        public string Description { get; set; }
        public bool? IsProject { get; set; } = false;

        // Soft delete
        public bool? IsDeleted { get; set; } = false;
        // Error properties for validation
        public bool NameError { get; set; }
        public bool DescriptionError { get; set; }
    }
}
