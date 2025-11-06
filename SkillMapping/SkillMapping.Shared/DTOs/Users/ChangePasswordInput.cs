using SkillMapping.Shared.Utilities;

using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.Users
{
    public class ChangePasswordInput
    {
        [Required(ErrorMessage = "userId" + Constants.REQUIRE_DATA)]
        public Guid UserId { get; set; }
        public string? Email { get; set; }

        //[Required(ErrorMessage = "password" + Constants.REQUIRE_DATA)]
        //[RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$", ErrorMessage = "password" + Constants.INVALID_DATA)]
        public string? OldPassword { get; set; }

        //[Required(ErrorMessage = "newPassword" + Constants.REQUIRE_DATA)]
        //[RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$", ErrorMessage = "newPassword" + Constants.INVALID_DATA)]
        public string? NewPassword { get; set; }

        //[Required(ErrorMessage = "confirmPassword" + Constants.REQUIRE_DATA)]
        //[RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$", ErrorMessage = "repeatPassword" + Constants.INVALID_DATA)]
        public string? ConfirmPassword { get; set; }
    }
}
