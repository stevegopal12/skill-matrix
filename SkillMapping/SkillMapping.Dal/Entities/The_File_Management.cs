using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace SkillMapping.Dal.Entities
{
    [Table("The_File_Management")]
    public class The_File_Management: ModelBase
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DefaultValue("gen_random_uuid()")]
        public Guid FileUID { get; set; }

        [NotNull]
        public string? FileName { get; set; }

        [NotNull]
        public double? FileSize { get; set; }

        [NotNull]
        public string? FilePath { get; set; }

        [NotNull]
        [StringLength(20)]
        public string? FileKind { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

    }
}
