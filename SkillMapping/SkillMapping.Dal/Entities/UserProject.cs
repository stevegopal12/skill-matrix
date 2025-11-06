using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Entities
{
    [Table("UserProject")]
    public class UserProject : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        // FK to UserProfile
        [Required]
        [ForeignKey("UserProfile")]
        public Guid UserProfileId { get; set; }
        public virtual UserProfile UserProfile { get; set; }

        // FK to Job (only when IsProject = true)
        [Required]
        [ForeignKey("Project")]
        public Guid ProjectId { get; set; }
        public virtual Job Project { get; set; }

    }
}
