using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs
{
    public class RefreshRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
        public string? UserId { get; set; } // optional
    }
}
