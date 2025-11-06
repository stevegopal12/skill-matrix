using SkillMapping.Shared.Properties;
using SkillMapping.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.Users
{
    public class AddUserInput
    {
        //[Required(ErrorMessage = "firstName" + Constants.REQUIRE_DATA)]
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        //[Required(ErrorMessage = "username" + Constants.REQUIRE_DATA)]
        //[RegularExpression("^[a-z0-9]+$", ErrorMessage = "username" + Constants.INVALID_DATA)]
        public string? Username { get; set; }

        [Required(ErrorMessageResourceName = Constants.REQUIRE_DATA, ErrorMessageResourceType = typeof(DTOValidateCulture))]
        [EmailAddress(ErrorMessageResourceName = Constants.INVALID_DATA, ErrorMessageResourceType = typeof(DTOValidateCulture))]
        public string Email { get; set; }

        //[Required(ErrorMessage = "password" + Constants.REQUIRE_DATA)]
        //[RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$", ErrorMessage = "password" + Constants.INVALID_DATA)]
        public string? Password { get; set; }

        public string? ConfirmPassword { get; set; } = "";

        //[RegularExpression("^(?!0+$)(\\+\\d{1,3}[- ]?)?(?!0+$)\\d{10,12}$", ErrorMessageResourceName = Constants.INVALID_DATA, ErrorMessageResourceType = typeof(DTOValidateCulture))]
        //public string? PhoneNumber { get; set; }
    }
}
