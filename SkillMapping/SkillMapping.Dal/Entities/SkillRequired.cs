using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Entities
{
    [Table("SkillRequired")]
    public class SkillRequired : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        // True is Highest Achieved | false is minimun required 
        public bool IsHighestAchieved { get; set; } = false;

        // FK to Job
        [Required]
        [ForeignKey("Job")]
        public Guid JobId { get; set; }
        public virtual Job Job { get; set; }

        // FK to Skill
        [Required]
        [ForeignKey("Skill")]
        public Guid SkillId { get; set; }
        public virtual Skill Skill { get; set; }

        // FK to MasterData (for Required Level)
        // Type 2
        [Required]
        [ForeignKey("RequiredLevel")]
        public Guid RequiredLevelId { get; set; }
        public virtual MasterData RequiredLevel { get; set; }
    }
}
