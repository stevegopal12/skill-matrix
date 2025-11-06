using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillMapping.Dal.Entities
{
    [Table("The_Background_Job")]
    public class The_BackgroundJob : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DefaultValue("gen_random_uuid()")]
        public Guid JobUid { get; set; }
        [Column(TypeName = "uuid")]
        public Guid ObjectUid { get; set; }
        public string? Status { get; set; } // "Queued", "Processing", "Completed", "Failed"
        public string? RawData { get; set; }
        public string? ErrorMessage { get; set; }

    }
}
