using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using SkillMapping.Shared.Enums;

namespace SkillMapping.Dal.Entities
{
    [Table("UserSkill")]
    public class UserSkill : ModelBase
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

        // Request status and approval fields
        [Required]
        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public string? RejectionReason { get; set; }
        
        // Certification field
        public string? Certification { get; set; }

        [ForeignKey("ApprovedBy")]
        [Column(TypeName = "uuid")]
        public Guid? ApprovedById { get; set; }
        public virtual The_User ApprovedBy { get; set; }
        
        public DateTime? ApprovedDate { get; set; }

    }
}
