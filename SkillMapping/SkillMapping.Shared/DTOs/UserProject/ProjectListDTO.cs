using System;
using System.Collections.Generic;

namespace SkillMapping.Shared.DTOs.UserProject
{
    public class ProjectListDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool? IsProject { get; set; }
        public DateTime AssignedDate { get; set; }
        public Guid? AssignedBy { get; set; }
        public string? AssignedByName { get; set; }
        public int UserCount { get; set; }
    }
}
