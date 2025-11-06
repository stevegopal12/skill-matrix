using SkillMapping.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.Users
{
    public class CreatePasswordInput
    {
        [Required(ErrorMessage = "userId" + Constants.REQUIRE_DATA)]
        public Guid UserId { get; set; }

        //[Required(ErrorMessage = "password" + Constants.REQUIRE_DATA)]
        //[RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$", ErrorMessage = "password" + Constants.INVALID_DATA)]
        public string? Password { get; set; }

        //[Required(ErrorMessage = "confirmPassword" + Constants.REQUIRE_DATA)]
        //[Compare("Password", ErrorMessage = "New Password doesn’t match. Please enter correctly.")]
        public string? ConfirmPassword { get; set; }
    }
}
