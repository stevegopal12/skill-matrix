using SkillMapping.Shared.Utilities;
using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.Roles
{
    public class RoleDTO
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "roleName" + Constants.REQUIRE_DATA)]
        public string Name { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
