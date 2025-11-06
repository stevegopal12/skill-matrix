using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillMapping.Dal.Entities
{
    [Table("Quest")]
    public class Quest : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        // Foreign Key to Badge
        [Required]
        [ForeignKey("Badge")]
        public Guid BadgeId { get; set; }
        public virtual Badge Badge { get; set; }

        // Foreign Key to Skill
        [Required]
        [ForeignKey("Skill")]
        public Guid SkillId { get; set; }
        public virtual Skill Skill { get; set; }

        // Foreign Key to MasterData (Skill Level - Type = 2)
        [Required]
        [ForeignKey("SkillLevel")]
        public Guid SkillLevelId { get; set; }
        public virtual MasterData SkillLevel { get; set; }
    }
}
