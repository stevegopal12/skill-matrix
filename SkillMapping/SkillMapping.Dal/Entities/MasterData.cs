using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkillMapping.Shared.Enums;


namespace SkillMapping.Dal.Entities
{
    [Table("MasterData")]
    public class MasterData : ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Required]
        public int? Type { get; set; }                

        [Required]
        public string TypeEnum { get; set; }

        [Required]
        public string Value { get; set; }

        [Required]
        public string DisplayValue { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public string Title { get; set; }

        [Required]
        public int? DisplayOrder { get; set; }

    }
}
