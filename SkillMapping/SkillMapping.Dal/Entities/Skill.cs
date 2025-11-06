using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Entities
{
    public class Skill : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid SkillId { get; set; }

        [Required]
        [MaxLength(200)]
        public string SkillName { get; set; }
        [Required]
        [MaxLength(5000)]
        public string SkillDescription { get; set; }

        // Foreign Key MasterData (Category)
        [Required]
        [ForeignKey("Category")]
        public Guid CategoryId { get; set; }

        public virtual MasterData Category { get; set; }
    }
}
