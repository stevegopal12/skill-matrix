using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace SkillMapping.Dal.Entities
{
    // Add profile data for application users by adding properties to the The_User class
    public class The_User : IdentityUser<Guid>
    {
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid? ModifiedBy { get; set; }

        public DateTime? DeletedDate { get; set; }

        [Column(TypeName = "uuid")]
        public Guid? DeletedBy { get; set; }

        // Navigation property to UserProfile
        public virtual UserProfile UserProfile { get; set; }
    }

}
