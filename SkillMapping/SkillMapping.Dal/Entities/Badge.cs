

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillMapping.Dal.Entities
{

    [Table("Badge")]
    public class Badge : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string? SubDescription { get; set; }
        public string ImgPath { get; set; }
        public int Point { get; set; }

    }
}
