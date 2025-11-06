using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SkillMapping.Dal.Entities
{
    public class The_UserTokens : IdentityUserToken<Guid>
    {
        [Column(TypeName = "uuid")]
        public Guid UserId { get; set; }
        public string LoginProvider { get; set; }
        public string Name { get; set; }
        public string Id { get; set; }
        public string Value { get; set; }
        public DateTime? CreatedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid? ModifiedBy { get; set; }

        public DateTime? DeletedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid? DeletedBy { get; set; }
    }
}
