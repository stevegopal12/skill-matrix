using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Entities
{
    [Table("BadgeQuest")]
    public class BadgeQuest : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        // Foreign Key to Quest
        [Required]
        [ForeignKey("Quest")]
        public Guid QuestId { get; set; }
        [JsonIgnore]
        public virtual Quest Quest { get; set; }
        // Foreign Key to UserProfile
        [Required]
        [ForeignKey("UserProfile")]
        public Guid UserProfileId { get; set; }
        [JsonIgnore]
        public virtual UserProfile UserProfile { get; set; }
        // Foreign Key to Quest
        [Required]
        [ForeignKey("Badge")]
        public Guid BadgeId { get; set; }
        [JsonIgnore]
        public virtual Badge Badge { get; set; }
        public bool Passed { get; set; } = false;
    }
}
