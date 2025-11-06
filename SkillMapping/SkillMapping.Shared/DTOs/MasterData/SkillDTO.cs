using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class SkillDTO
    {

        public Guid SkillId { get; set; }
        [Required(ErrorMessage = "Skill Name type is required.")]
        [StringLength(200, ErrorMessage = "Skill Name cannot exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "Skill Name must be at least 2 characters.")]
        public string SkillName { get; set; }
        public bool SkillNameError { get; set; }
        [Required(ErrorMessage = "Skill Description type is required.")]
        [MinLength(2, ErrorMessage = "Skill Description must be at least 2 characters.")]
        [StringLength(5000, ErrorMessage = "Skill Description cannot exceed 5000 characters.")]
        public string SkillDescription { get; set; }
        public bool SkillDescriptionError { get; set; }
        [Required(ErrorMessage = "Skill Description type is required.")]
        public Guid? CategoryId { get; set; }
        public bool CategoryIdError { get; set; }
        public string? CategoryName { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public MasterDataDTO? Category { get; set; }
    }
}
