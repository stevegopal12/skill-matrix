using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public interface ITypeDto
    {
        Guid Id { get; set; }
        string Name { get; set; }
    }
}
