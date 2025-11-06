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
    [Table("Rank")]
    public class Rank : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        // Foreign Key to UserProfile
        [Required]
        [ForeignKey("UserProfile")]
        public Guid UserProfileId { get; set; }
        [JsonIgnore]
        public virtual UserProfile UserProfile { get; set; }
        public int TotalPoint { get; set; }
        public int TotalBadgePassed { get; set; }
        [NotMapped]
        public int CurrentRank { get; set; }
    }
  
}
