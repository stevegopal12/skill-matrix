using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SkillMapping.Dal.Entities
{
    public class The_UserRoles : IdentityUserRole<Guid>
    {
        [Key]
        [Column(TypeName = "uuid")]
        [DefaultValue("gen_random_uuid()")]
        public Guid Id { get; set; }
    }
}
