using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SkillMapping.Dal.Entities
{
    [Table("The_UserSetting")]
    public class The_UserSetting : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DefaultValue("gen_random_uuid()")]
        public Guid UserSettingId { get; set; }
        [Column("Setting")]
        public string Setting { get; set; }

        [Column(TypeName = "uuid")]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")] 
        [JsonIgnore]
        public virtual The_User User { get; set; }
    }
}
