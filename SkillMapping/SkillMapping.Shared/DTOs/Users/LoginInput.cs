using SkillMapping.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.Users
{
    public class LoginInput
    {
        public string Email { get; set; }

        //[Required(ErrorMessage = "password" + Constants.REQUIRE_DATA)]
        public string? Password { get; set; }

        public bool RememberMe { get; set; } = false;

        //[RequiredEnum(ErrorMessage = "authType" + Constants.REQUIRE_DATA)]
        public AuthTypeEnum? AuthType { get; set; }
    }
}
