using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.Utilities
{
    public class RequiredEnumAttribute : RequiredAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
                return false;
            else
                return true;
        }
    }
}
