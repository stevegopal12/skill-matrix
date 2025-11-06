using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class CertificationTypeDTO : ITypeDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Certification Type name is required.")]
        [StringLength(200, ErrorMessage = "Certification Type name cannot exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "Certification Type name must be at least 2 characters.")]
        public string Name { get; set; }
    }
}
