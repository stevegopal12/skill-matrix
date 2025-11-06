using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillMapping.Dal.Entities
{
    public class The_Role : IdentityRole<Guid>
    {
        public DateTime CreatedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid? ModifiedBy { get; set; }

        public DateTime? DeletedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid? DeletedBy { get; set; }

        //public ICollection<RolePermission> RolePermissions { get; set; }
    }
}
