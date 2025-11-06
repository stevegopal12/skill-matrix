using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;

namespace SkillMapping.Dal.Entities
{
    [Table("UserProfile")]
    public class UserProfile : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        // Foreign Key to The_User
        [Required]
        [ForeignKey("User")]
        public Guid UserId { get; set; }
        [JsonIgnore]
        public virtual The_User User { get; set; }

        // Foreign Key to Job (Job Title)
        [ForeignKey("Job")]
        public Guid? JobId { get; set; }
        public virtual Job Job { get; set; }

        // Foreign Key to MasterData (Department - Type = 3)
        [ForeignKey("Department")]
        public Guid? DepartmentId { get; set; }
        public virtual MasterData Department { get; set; }

        // Navigation property for UserSkills (many-to-many with Skill)
        public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();

    }
}
